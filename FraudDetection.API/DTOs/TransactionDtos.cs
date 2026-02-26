namespace FraudDetection.API.DTOs
{
    public class CreateTransactionDto
    {
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public string MerchantCategory { get; set; } = string.Empty;
        public string MerchantName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class TransactionDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public string MerchantCategory { get; set; } = string.Empty;
        public string MerchantName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public decimal FraudScore { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<string> FraudSignals { get; set; } = new();
        public string? RiskLevel { get; set; }
    }

    public class FraudAlertDto
    {
        public Guid Id { get; set; }
        public Guid TransactionId { get; set; }
        public decimal FraudScore { get; set; }
        public List<string> Reasons { get; set; } = new();
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
