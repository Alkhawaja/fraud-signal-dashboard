# Fraud Signal Dashboard

Real-time fraud detection and risk scoring system for financial transactions. Built with .NET/C# and SQL Server.

## Features

- 🚨 **Real-Time Fraud Detection**: ML-based risk scoring on every transaction
- 📊 **Risk Scoring Engine**: Multi-factor analysis (amount anomaly, geographic, velocity)
- 🎯 **Automated Alerts**: Immediate notification of flagged/blocked transactions
- 👤 **User Risk Profiling**: Track user behavior and flag high-risk accounts
- 🔍 **Full Dashboard**: Metrics, alerts, trends, and transaction history
- 📈 **Analytics**: Fraud rate tracking, signal analysis, and trend reports
- 🔐 **Security**: Transaction blocking and manual review workflows

## Tech Stack

- **Language**: C# 12 (.NET 8)
- **Database**: SQL Server 2022
- **Framework**: ASP.NET Core 8
- **ORM**: Entity Framework Core
- **API Docs**: Swagger/OpenAPI

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server 2022+ (or Docker)
- Docker & Docker Compose (optional)

### Run with Docker

```bash
docker-compose up --build
```

API available at: http://localhost:5000
Swagger UI: http://localhost:5000/swagger

### Local Development

Update connection string in `appsettings.Development.json` and run:

```bash
cd FraudDetection.API
dotnet restore
dotnet ef database update
dotnet run
```

## API Endpoints

### Transactions

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/transactions` | Submit transaction for analysis |
| GET | `/api/transactions/{id}` | Get transaction details |
| GET | `/api/transactions` | List transactions (filters: userId, status) |

### Dashboard

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/dashboard/metrics` | Get 24-hour fraud metrics |
| GET | `/api/dashboard/high-risk-transactions` | List high-risk transactions |
| GET | `/api/dashboard/open-alerts` | Get active fraud alerts |

### Example: Create Transaction

```bash
curl -X POST http://localhost:5000/api/transactions \
  -H "Content-Type: application/json" \
  -d '{
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "amount": 5000,
    "merchantCategory": "Cryptocurrency",
    "merchantName": "BitExchange",
    "country": "JP"
  }'
```

### Example: Get Metrics

```
GET /api/dashboard/metrics
```

Response:
```json
{
  "totalTransactions": 1250,
  "flaggedTransactions": 45,
  "flagRate": 3.6,
  "avgFraudScore": 28.4,
  "openAlerts": 12,
  "highRiskUsers": 5
}
```

## Fraud Scoring Factors

| Factor | Max Points | Description |
|--------|-----------|-------------|
| Amount Anomaly | 25 | Amount > 5x user average |
| Merchant Category | 15 | High-risk categories (casino, crypto, etc.) |
| Geographic Anomaly | 20 | Impossible travel or new country |
| Transaction Velocity | 10 | >5 transactions in 1 hour |
| User Risk Profile | 8 | User marked as high-risk |
| **Total** | **100** | Score determines action |

## Risk Actions

- **Score 0-50**: Approved (low-medium risk)
- **Score 50-70**: Flagged (medium-high risk, manual review)
- **Score 70-85**: Flagged (high risk)
- **Score 85+**: Blocked (critical risk)

## Database Schema

### Transactions
- `Id` (GUID, PK)
- `UserId` (GUID, FK)
- `Amount` (decimal)
- `MerchantCategory` (string)
- `MerchantName` (string)
- `Country` (string)
- `Timestamp` (datetime)
- `FraudScore` (decimal 0-100)
- `Status` (string: pending, approved, flagged, blocked)
- `FraudSignals` (string array)
- `RiskLevel` (string: low, medium, high, critical)

### UserProfiles
- `Id` (GUID, PK)
- `Email` (string)
- `Country` (string)
- `CreatedAt` (datetime)
- `AverageTransactionAmount` (decimal)
- `TotalTransactions` (int)
- `FlaggedTransactions` (int)
- `IsHighRisk` (bool)

### FraudAlerts
- `Id` (GUID, PK)
- `TransactionId` (GUID, FK)
- `FraudScore` (decimal)
- `Reasons` (string array)
- `Status` (string: open, investigating, resolved, false_positive)
- `CreatedAt` (datetime)
- `ResolvedAt` (datetime, nullable)
- `Resolution` (string, nullable)

## Testing

Run tests with:

```bash
dotnet test
```

## License

MIT
