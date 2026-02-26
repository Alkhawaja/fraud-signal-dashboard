namespace FraudDetection.API.Models
{
    /// <summary>
    /// Represents a financial transaction
    /// </summary>
    public class Transaction
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string MerchantCategory { get; set; } = string.Empty;
        public string MerchantName { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public decimal FraudScore { get; set; } // 0-100
        public string Status { get; set; } = "pending"; // pending, approved, flagged, blocked
        public List<string> FraudSignals { get; set; } = new();
        public string? RiskLevel { get; set; } // low, medium, high, critical
    }

    /// <summary>
    /// User profile for context in fraud detection
    /// </summary>
    public class UserProfile
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal AverageTransactionAmount { get; set; }
        public int TotalTransactions { get; set; }
        public int FlaggedTransactions { get; set; }
        public bool IsHighRisk { get; set; }

        public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }

    /// <summary>
    /// Fraud alert for review by analysts
    /// </summary>
    public class FraudAlert
    {
        public Guid Id { get; set; }
        public Guid TransactionId { get; set; }
        public decimal FraudScore { get; set; }
        public List<string> Reasons { get; set; } = new();
        public string Status { get; set; } = "open"; // open, investigating, resolved, false_positive
        public DateTime CreatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? Resolution { get; set; }

        public virtual Transaction? Transaction { get; set; }
    }
}
