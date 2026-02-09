using System;

namespace FraudDetectionSystem.Domain
{
    using FraudDetectionSystem.States;

    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }
        public DateTime Timestamp { get; set; }
        public int AccountId { get; set; }
        public Account Account { get; set; }
        public TransactionAnalysis Analysis { get; set; }

        // State pattern - current state
        public ITransactionState CurrentState { get; set; }

        public Transaction()
        {
            Timestamp = DateTime.UtcNow;
            CurrentState = new PendingState();
        }

        public void SetState(ITransactionState state)
        {
            CurrentState = state;
            CurrentState.Handle(this);
        }
    }

    public class TransactionAnalysis
    {
        public int Id { get; set; }
        public int TransactionId { get; set; }
        public Transaction Transaction { get; set; }
        public double RiskScore { get; set; }
        public string Decision { get; set; }
        public string Details { get; set; }
        public DateTime AnalyzedAt { get; set; }

        public TransactionAnalysis()
        {
            AnalyzedAt = DateTime.UtcNow;
        }
    }
}
