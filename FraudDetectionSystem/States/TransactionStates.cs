using System;

namespace FraudDetectionSystem.States
{
    using FraudDetectionSystem.Domain;

    public interface ITransactionState
    {
        string StateName { get; }
        void Handle(Transaction transaction);
        void Approve(Transaction transaction);
        void Reject(Transaction transaction);
        void MarkSuspicious(Transaction transaction);
    }

    public class PendingState : ITransactionState
    {
        public string StateName => "PENDING";

        public void Handle(Transaction transaction)
        {
            Console.WriteLine($"Transaction {transaction.Id} is now PENDING analysis");
        }

        public void Approve(Transaction transaction)
        {
            transaction.SetState(new ApprovedState());
        }

        public void Reject(Transaction transaction)
        {
            transaction.SetState(new BlockedState());
        }

        public void MarkSuspicious(Transaction transaction)
        {
            transaction.SetState(new SuspiciousState());
        }
    }

    public class ApprovedState : ITransactionState
    {
        public string StateName => "ACCEPTED";

        public void Handle(Transaction transaction)
        {
            Console.WriteLine($"Transaction {transaction.Id} ACCEPTED");
        }

        public void Approve(Transaction transaction)
        {
            throw new InvalidOperationException("Transaction already approved");
        }

        public void Reject(Transaction transaction)
        {
            throw new InvalidOperationException("Cannot reject approved transaction");
        }

        public void MarkSuspicious(Transaction transaction)
        {
            throw new InvalidOperationException("Cannot mark approved transaction as suspicious");
        }
    }

    public class SuspiciousState : ITransactionState
    {
        public string StateName => "SUSPICIOUS";

        public void Handle(Transaction transaction)
        {
            Console.WriteLine($"Transaction {transaction.Id} marked as SUSPICIOUS - requires review");
        }

        public void Approve(Transaction transaction)
        {
            transaction.SetState(new ApprovedState());
        }

        public void Reject(Transaction transaction)
        {
            transaction.SetState(new BlockedState());
        }

        public void MarkSuspicious(Transaction transaction)
        {
            // Already suspicious
        }
    }

    public class BlockedState : ITransactionState
    {
        public string StateName => "BLOCKED";

        public void Handle(Transaction transaction)
        {
            Console.WriteLine($"Transaction {transaction.Id} BLOCKED due to high risk");
        }

        public void Approve(Transaction transaction)
        {
            throw new InvalidOperationException("Cannot approve blocked transaction");
        }

        public void Reject(Transaction transaction)
        {
            // Already blocked
        }

        public void MarkSuspicious(Transaction transaction)
        {
            throw new InvalidOperationException("Transaction already blocked");
        }
    }
}
