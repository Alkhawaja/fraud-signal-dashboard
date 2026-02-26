using FraudDetection.API.Data;
using FraudDetection.API.Models;
using Microsoft.EntityFrameworkCore;

namespace FraudDetection.API.Services
{
    /// <summary>
    /// Fraud detection service - scoring and risk assessment
    /// </summary>
    public class FraudDetectionService
    {
        private readonly FraudDetectionContext _context;
        private readonly ILogger<FraudDetectionService> _logger;

        // Fraud detection thresholds
        private const decimal HIGH_RISK_THRESHOLD = 70m;
        private const decimal CRITICAL_THRESHOLD = 85m;
        private const decimal AMOUNT_ANOMALY_MULTIPLIER = 5m;

        public FraudDetectionService(FraudDetectionContext context, ILogger<FraudDetectionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Analyze transaction for fraud signals and compute risk score
        /// </summary>
        public async Task<(decimal Score, List<string> Signals)> AnalyzeTransactionAsync(Transaction transaction)
        {
            var signals = new List<string>();
            decimal score = 0m;

            // Get user profile for comparison
            var user = await _context.UserProfiles.FirstOrDefaultAsync(u => u.Id == transaction.UserId);

            // 1. Amount anomaly detection (0-35 points)
            if (user != null && transaction.Amount > user.AverageTransactionAmount * AMOUNT_ANOMALY_MULTIPLIER)
            {
                score += 25;
                signals.Add("Unusual amount for user");
            }

            // 2. Merchant category risk (0-20 points)
            var highRiskCategories = new[] { "Casino", "Bar", "Jewelry", "Electronics", "Cryptocurrency" };
            if (highRiskCategories.Contains(transaction.MerchantCategory))
            {
                score += 15;
                signals.Add("High-risk merchant category");
            }

            // 3. Geographic anomaly (0-25 points)
            if (user != null && !transaction.Country.Equals(user.Country, StringComparison.OrdinalIgnoreCase))
            {
                var lastLocalTx = await _context.Transactions
                    .Where(t => t.UserId == user.Id && t.Country == user.Country)
                    .OrderByDescending(t => t.Timestamp)
                    .FirstOrDefaultAsync();

                if (lastLocalTx != null && (transaction.Timestamp - lastLocalTx.Timestamp).TotalHours < 2)
                {
                    score += 20;
                    signals.Add("Impossible travel time");
                }
                else
                {
                    score += 10;
                    signals.Add("Transaction in different country");
                }
            }

            // 4. Velocity checks (0-15 points)
            var recentTransactionCount = await _context.Transactions
                .Where(t => t.UserId == transaction.UserId && t.Timestamp > DateTime.UtcNow.AddHours(-1))
                .CountAsync();

            if (recentTransactionCount > 5)
            {
                score += 10;
                signals.Add("High transaction velocity");
            }

            // 5. User risk profile (0-10 points)
            if (user != null && user.IsHighRisk)
            {
                score += 8;
                signals.Add("User marked as high-risk");
            }

            // Cap score at 100
            score = Math.Min(score, 100);

            _logger.LogInformation("Transaction {TxId} scored {Score} with {SignalCount} signals",
                transaction.Id, score, signals.Count);

            return (score, signals);
        }

        /// <summary>
        /// Process an incoming transaction (create and analyze)
        /// </summary>
        public async Task<Transaction> ProcessTransactionAsync(Guid userId, decimal amount, string category, string merchant, string country)
        {
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Amount = amount,
                MerchantCategory = category,
                MerchantName = merchant,
                Country = country,
                Timestamp = DateTime.UtcNow,
                Status = "pending"
            };

            // Analyze for fraud
            var (score, signals) = await AnalyzeTransactionAsync(transaction);
            transaction.FraudScore = score;
            transaction.FraudSignals = signals;

            // Determine status and risk level
            if (score >= CRITICAL_THRESHOLD)
            {
                transaction.Status = "blocked";
                transaction.RiskLevel = "critical";
            }
            else if (score >= HIGH_RISK_THRESHOLD)
            {
                transaction.Status = "flagged";
                transaction.RiskLevel = "high";
            }
            else if (score >= 50)
            {
                transaction.RiskLevel = "medium";
            }
            else
            {
                transaction.RiskLevel = "low";
                transaction.Status = "approved";
            }

            _context.Transactions.Add(transaction);

            // Create alert if flagged
            if (transaction.Status == "flagged" || transaction.Status == "blocked")
            {
                var alert = new FraudAlert
                {
                    Id = Guid.NewGuid(),
                    TransactionId = transaction.Id,
                    FraudScore = score,
                    Reasons = signals,
                    CreatedAt = DateTime.UtcNow
                };
                _context.FraudAlerts.Add(alert);
            }

            await _context.SaveChangesAsync();
            return transaction;
        }

        /// <summary>
        /// Get dashboard metrics/summary
        /// </summary>
        public async Task<Dictionary<string, object>> GetDashboardMetricsAsync()
        {
            var last24Hours = DateTime.UtcNow.AddHours(-24);

            var totalTransactions = await _context.Transactions
                .Where(t => t.Timestamp > last24Hours)
                .CountAsync();

            var flaggedCount = await _context.Transactions
                .Where(t => t.Timestamp > last24Hours && (t.Status == "flagged" || t.Status == "blocked"))
                .CountAsync();

            var avgScore = await _context.Transactions
                .Where(t => t.Timestamp > last24Hours)
                .AverageAsync(t => t.FraudScore);

            var openAlerts = await _context.FraudAlerts
                .Where(a => a.Status == "open")
                .CountAsync();

            var highRiskUsers = await _context.UserProfiles
                .Where(u => u.IsHighRisk)
                .CountAsync();

            return new Dictionary<string, object>
            {
                { "totalTransactions", totalTransactions },
                { "flaggedTransactions", flaggedCount },
                { "flagRate", totalTransactions > 0 ? (decimal)flaggedCount / totalTransactions * 100 : 0 },
                { "avgFraudScore", Math.Round(avgScore, 2) },
                { "openAlerts", openAlerts },
                { "highRiskUsers", highRiskUsers }
            };
        }

        /// <summary>
        /// Get high-risk transactions
        /// </summary>
        public async Task<List<Transaction>> GetRiskyTransactionsAsync(int limit = 20)
        {
            return await _context.Transactions
                .Where(t => t.FraudScore > 50)
                .OrderByDescending(t => t.FraudScore)
                .Take(limit)
                .ToListAsync();
        }
    }
}
