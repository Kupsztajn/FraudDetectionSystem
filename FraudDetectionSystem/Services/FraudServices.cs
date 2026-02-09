using System;
using System.Collections.Generic;
using System.Linq;
using FraudDetectionSystem.Observers;

namespace FraudDetectionSystem.Services
{
    using FraudDetectionSystem.Domain;
    using FraudDetectionSystem.Strategies;
    using FraudDetectionSystem.Observers;

    // Single Responsibility: Only analyzes risk
    public class RiskAnalysisService
    {
        private readonly List<IRiskAnalysisStrategy> _strategies;

        public RiskAnalysisService()
        {
            _strategies = new List<IRiskAnalysisStrategy>
            {
                new AmountRiskStrategy(),
                new LocationRiskStrategy(),
                new FrequencyRiskStrategy(),
                new AccountAgeRiskStrategy(),
                new TimePatternRiskStrategy()
            };
        }

        public double AnalyzeTransaction(Transaction transaction, Account account)
        {
            var riskScores = new List<double>();

            Console.WriteLine($"\n--- Analyzing Transaction {transaction.Id} ---");

            foreach (var strategy in _strategies)
            {
                var score = strategy.CalculateRisk(transaction, account);
                riskScores.Add(score);
                Console.WriteLine($"{strategy.RuleName}: {score:F2}");
            }

            // Weighted average with emphasis on highest risks
            var sortedScores = riskScores.OrderByDescending(s => s).ToList();
            var weightedScore = (sortedScores[0] * 0.4) + 
                               (sortedScores[1] * 0.3) + 
                               (riskScores.Average() * 0.3);

            Console.WriteLine($"Final Risk Score: {weightedScore:F2}");

            return weightedScore;
        }
    }

    // Single Responsibility: Makes decisions based on risk
    public class DecisionService
    {
        private const double SuspiciousThreshold = 0.51;
        private const double BlockedThreshold = 0.65;

        public string MakeDecision(double riskScore)
        {
            if (riskScore >= BlockedThreshold)
                return "BLOCKED";
            if (riskScore >= SuspiciousThreshold)
                return "SUSPICIOUS";

            return "ACCEPTED";
        }
    }

    // Single Responsibility: Manages observers
    public class NotificationService
    {
        private readonly List<ITransactionObserver> _observers;

        public NotificationService()
        {
            _observers = new List<ITransactionObserver>();
        }

        public void Subscribe(ITransactionObserver observer)
        {
            _observers.Add(observer);
        }

        public void Unsubscribe(ITransactionObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify(Transaction transaction, TransactionAnalysis analysis)
        {
            foreach (var observer in _observers)
            {
                observer.OnTransactionAnalyzed(transaction, analysis);
            }
        }
    }

    // Facade: Orchestrates the entire fraud detection process
    public class FraudDetectionFacade
    {
        private readonly RiskAnalysisService _riskAnalysis;
        private readonly DecisionService _decisionService;
        private readonly NotificationService _notificationService;

        public FraudDetectionFacade()
        {
            _riskAnalysis = new RiskAnalysisService();
            _decisionService = new DecisionService();
            _notificationService = new NotificationService();

            // Register observers
            _notificationService.Subscribe(new EmailNotificationObserver());
            _notificationService.Subscribe(new SmsNotificationObserver());
            _notificationService.Subscribe(new LoggingObserver());
            _notificationService.Subscribe(new SecurityTeamObserver());
        }

        public TransactionAnalysis ProcessTransaction(Transaction transaction, Account account)
        {
            // Calculate risk
            var riskScore = _riskAnalysis.AnalyzeTransaction(transaction, account);

            // Make decision
            var decision = _decisionService.MakeDecision(riskScore);

            // Update transaction state
            switch (decision)
            {
                case "ACCEPTED":
                    transaction.CurrentState.Approve(transaction);
                    break;
                case "SUSPICIOUS":
                    transaction.CurrentState.MarkSuspicious(transaction);
                    break;
                case "BLOCKED":
                    transaction.CurrentState.Reject(transaction);
                    break;
            }

            // Create analysis record
            var analysis = new TransactionAnalysis
            {
                TransactionId = transaction.Id,
                Transaction = transaction,
                RiskScore = riskScore,
                Decision = decision,
                Details = $"Analyzed by {typeof(FraudDetectionFacade).Name}"
            };

            // Notify observers
            _notificationService.Notify(transaction, analysis);

            return analysis;
        }
    }
}
