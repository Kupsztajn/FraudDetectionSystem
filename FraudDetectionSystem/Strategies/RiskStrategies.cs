using System;
using System.Linq;

namespace FraudDetectionSystem.Strategies
{
    using FraudDetectionSystem.Domain;

    public interface IRiskAnalysisStrategy
    {
        string RuleName { get; }
        double CalculateRisk(Transaction transaction, Account account);
    }

    // High amount transactions are risky
    public class AmountRiskStrategy : IRiskAnalysisStrategy
    {
        private readonly decimal _highAmountThreshold;
        private readonly decimal _criticalAmountThreshold;

        public string RuleName => "Amount Risk Analysis";

        public AmountRiskStrategy(decimal highAmount = 10000, decimal criticalAmount = 50000)
        {
            _highAmountThreshold = highAmount;
            _criticalAmountThreshold = criticalAmount;
        }

        public double CalculateRisk(Transaction transaction, Account account)
        {
            if (transaction.Amount > _criticalAmountThreshold)
                return 0.8;
            if (transaction.Amount > _highAmountThreshold)
                return 0.5;
            if (transaction.Amount > account.Balance * 0.8m)
                return 0.6; // Spending most of balance

            return 0.1;
        }
    }

    // Foreign locations are risky
    public class LocationRiskStrategy : IRiskAnalysisStrategy
    {
        public string RuleName => "Location Risk Analysis";

        public double CalculateRisk(Transaction transaction, Account account)
        {
            if (string.IsNullOrEmpty(transaction.Location))
                return 0.3;

            if (transaction.Location != account.Country)
                return 0.6; // Foreign transaction

            return 0.1;
        }
    }

    // High frequency of transactions is risky
    public class FrequencyRiskStrategy : IRiskAnalysisStrategy
    {
        public string RuleName => "Frequency Risk Analysis";

        public double CalculateRisk(Transaction transaction, Account account)
        {
            var recentTransactions = account.Transactions
                .Where(t => t.Timestamp > DateTime.UtcNow.AddHours(-24))
                .Count();

            if (recentTransactions > 20)
                return 0.9;
            if (recentTransactions > 10)
                return 0.6;
            if (recentTransactions > 5)
                return 0.3;

            return 0.1;
        }
    }

    // New accounts are riskier
    public class AccountAgeRiskStrategy : IRiskAnalysisStrategy
    {
        public string RuleName => "Account Age Risk Analysis";

        public double CalculateRisk(Transaction transaction, Account account)
        {
            var accountAge = DateTime.UtcNow - account.CreatedAt;

            if (accountAge.TotalDays < 7)
                return 0.7;
            if (accountAge.TotalDays < 30)
                return 0.4;
            if (accountAge.TotalDays < 90)
                return 0.2;

            return 0.05;
        }
    }

    // Unusual time patterns
    public class TimePatternRiskStrategy : IRiskAnalysisStrategy
    {
        public string RuleName => "Time Pattern Risk Analysis";

        public double CalculateRisk(Transaction transaction, Account account)
        {
            var hour = transaction.Timestamp.Hour;

            // Transactions between 2 AM and 5 AM are suspicious
            if (hour >= 2 && hour <= 5)
                return 0.5;

            return 0.1;
        }
    }
}
