using FraudDetection.API.DTOs;
using FraudDetection.API.Services;
using FraudDetection.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FraudDetection.API.Controllers
{
    /// <summary>
    /// Transaction and fraud detection endpoints
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly FraudDetectionService _fraudService;
        private readonly FraudDetectionContext _context;
        private readonly ILogger<TransactionsController> _logger;

        public TransactionsController(
            FraudDetectionService fraudService,
            FraudDetectionContext context,
            ILogger<TransactionsController> logger)
        {
            _fraudService = fraudService;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Create and analyze a new transaction
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> CreateTransaction([FromBody] CreateTransactionDto dto)
        {
            var transaction = await _fraudService.ProcessTransactionAsync(
                dto.UserId,
                dto.Amount,
                dto.MerchantCategory,
                dto.MerchantName,
                dto.Country
            );

            var txDto = MapToDto(transaction);
            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, txDto);
        }

        /// <summary>
        /// Get a specific transaction
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult> GetTransaction(Guid id)
        {
            var tx = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id);
            if (tx is null)
                return NotFound();

            return Ok(MapToDto(tx));
        }

        /// <summary>
        /// Get recent transactions with optional filters
        /// </summary>
        [HttpGet]
        public async Task<ActionResult> GetTransactions(
            [FromQuery] Guid? userId,
            [FromQuery] string? status,
            [FromQuery] int? limit = 50)
        {
            var query = _context.Transactions.AsQueryable();

            if (userId.HasValue)
                query = query.Where(t => t.UserId == userId);

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            var transactions = await query
                .OrderByDescending(t => t.Timestamp)
                .Take(limit ?? 50)
                .ToListAsync();

            return Ok(transactions.Select(MapToDto));
        }

        private static TransactionDto MapToDto(Models.Transaction tx)
        {
            return new TransactionDto
            {
                Id = tx.Id,
                UserId = tx.UserId,
                Amount = tx.Amount,
                MerchantCategory = tx.MerchantCategory,
                MerchantName = tx.MerchantName,
                Country = tx.Country,
                Timestamp = tx.Timestamp,
                FraudScore = tx.FraudScore,
                Status = tx.Status,
                FraudSignals = tx.FraudSignals,
                RiskLevel = tx.RiskLevel
            };
        }
    }

    /// <summary>
    /// Dashboard and analytics endpoints
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly FraudDetectionService _fraudService;
        private readonly FraudDetectionContext _context;

        public DashboardController(
            FraudDetectionService fraudService,
            FraudDetectionContext context)
        {
            _fraudService = fraudService;
            _context = context;
        }

        /// <summary>
        /// Get fraud detection metrics (24-hour window)
        /// </summary>
        [HttpGet("metrics")]
        public async Task<ActionResult> GetMetrics()
        {
            var metrics = await _fraudService.GetDashboardMetricsAsync();
            return Ok(metrics);
        }

        /// <summary>
        /// Get high-risk transactions
        /// </summary>
        [HttpGet("high-risk-transactions")]
        public async Task<ActionResult> GetHighRiskTransactions([FromQuery] int? limit = 20)
        {
            var txs = await _fraudService.GetRiskyTransactionsAsync(limit ?? 20);
            return Ok(txs.Select(t => new
            {
                t.Id,
                t.UserId,
                t.Amount,
                t.MerchantName,
                t.FraudScore,
                t.RiskLevel,
                t.Timestamp
            }));
        }

        /// <summary>
        /// Get active fraud alerts
        /// </summary>
        [HttpGet("open-alerts")]
        public async Task<ActionResult> GetOpenAlerts([FromQuery] int? limit = 20)
        {
            var alerts = await _context.FraudAlerts
                .Where(a => a.Status == "open")
                .OrderByDescending(a => a.FraudScore)
                .Take(limit ?? 20)
                .Select(a => new
                {
                    a.Id,
                    a.TransactionId,
                    a.FraudScore,
                    a.Reasons,
                    a.CreatedAt
                })
                .ToListAsync();

            return Ok(alerts);
        }
    }
}
