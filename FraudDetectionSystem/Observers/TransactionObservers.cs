using System;

namespace FraudDetectionSystem.Observers
{
    using FraudDetectionSystem.Domain;

    public interface ITransactionObserver
    {
        void OnTransactionAnalyzed(Transaction transaction, TransactionAnalysis analysis);
    }

    public class EmailNotificationObserver : ITransactionObserver
    {
        public void OnTransactionAnalyzed(Transaction transaction, TransactionAnalysis analysis)
        {
            if (transaction?.Account?.User == null) return;

            if (analysis.Decision == "SUSPICIOUS" || analysis.Decision == "BLOCKED")
            {
                Console.WriteLine("[EMAIL] Sending alert to user " + transaction.Account.User.Email);
                Console.WriteLine("[EMAIL] Transaction " + transaction.Id + " - Status: " + analysis.Decision);
                Console.WriteLine("[EMAIL] Risk Score: " + analysis.RiskScore.ToString("F2"));
            }
        }
    }

    public class SmsNotificationObserver : ITransactionObserver
    {
        public void OnTransactionAnalyzed(Transaction transaction, TransactionAnalysis analysis)
        {
            if (analysis.Decision == "BLOCKED")
            {
                Console.WriteLine("[SMS] ALERT: Transaction " + transaction.Id + " blocked!");
                Console.WriteLine("[SMS] Amount: " + transaction.Amount.ToString("C") + " at " + transaction.Location);
            }
        }
    }

    public class LoggingObserver : ITransactionObserver
    {
        public void OnTransactionAnalyzed(Transaction transaction, TransactionAnalysis analysis)
        {
            Console.WriteLine("[LOG] Transaction Analysis Complete");
            Console.WriteLine("[LOG] ID: " + transaction.Id + ", Decision: " + analysis.Decision + ", Score: " + analysis.RiskScore.ToString("F2"));
        }
    }

    public class SecurityTeamObserver : ITransactionObserver
    {
        public void OnTransactionAnalyzed(Transaction transaction, TransactionAnalysis analysis)
        {
            if (analysis.RiskScore > 0.8)
            {
                Console.WriteLine("[SECURITY] HIGH RISK ALERT!");
                Console.WriteLine("[SECURITY] Transaction " + transaction.Id + " requires immediate review");
                var email = transaction.Account?.User?.Email ?? "<unknown>";
                Console.WriteLine("[SECURITY] User: " + email + ", Amount: " + transaction.Amount.ToString("C"));
            }
        }
    }
}
