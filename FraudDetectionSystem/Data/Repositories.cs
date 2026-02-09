using System.Collections.Generic;
using System.Linq;

namespace FraudDetectionSystem.Data
{
    using FraudDetectionSystem.Domain;

    // Repository interface (Dependency Inversion Principle)
    public interface IRepository<T> where T : class
    {
        T GetById(int id);
        IEnumerable<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }

    // In-memory repository implementation
    public class InMemoryRepository<T> : IRepository<T> where T : class
    {
        protected readonly Dictionary<int, T> _storage;
        protected int _nextId;

        public InMemoryRepository()
        {
            _storage = new Dictionary<int, T>();
            _nextId = 1;
        }

        public T GetById(int id)
        {
            return _storage.ContainsKey(id) ? _storage[id] : null;
        }

        public IEnumerable<T> GetAll()
        {
            return _storage.Values.ToList();
        }

        public void Add(T entity)
        {
            // Use reflection to set Id property
            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty != null)
            {
                idProperty.SetValue(entity, _nextId);
                _storage[_nextId] = entity;
                _nextId++;
            }
        }

        public void Update(T entity)
        {
            var idProperty = typeof(T).GetProperty("Id");
            if (idProperty != null)
            {
                var id = (int)idProperty.GetValue(entity);
                if (_storage.ContainsKey(id))
                {
                    _storage[id] = entity;
                }
            }
        }

        public void Delete(int id)
        {
            if (_storage.ContainsKey(id))
            {
                _storage.Remove(id);
            }
        }
    }

    // Specialized repositories for domain entities
    public class UserRepository : InMemoryRepository<User>
    {
        public User GetByEmail(string email)
        {
            return _storage.Values.FirstOrDefault(u => u.Email == email);
        }
    }

    public class AccountRepository : InMemoryRepository<Account>
    {
        public Account GetByAccountNumber(string accountNumber)
        {
            return _storage.Values.FirstOrDefault(a => a.AccountNumber == accountNumber);
        }

        public IEnumerable<Account> GetByUserId(int userId)
        {
            return _storage.Values.Where(a => a.UserId == userId).ToList();
        }
    }

    public class TransactionRepository : InMemoryRepository<Transaction>
    {
        public IEnumerable<Transaction> GetByAccountId(int accountId)
        {
            return _storage.Values.Where(t => t.AccountId == accountId).ToList();
        }

        public IEnumerable<Transaction> GetRecentTransactions(int accountId, int hours)
        {
            var cutoffTime = System.DateTime.UtcNow.AddHours(-hours);
            return _storage.Values
                .Where(t => t.AccountId == accountId && t.Timestamp > cutoffTime)
                .OrderByDescending(t => t.Timestamp)
                .ToList();
        }
    }

    public class TransactionAnalysisRepository : InMemoryRepository<TransactionAnalysis>
    {
        public TransactionAnalysis GetByTransactionId(int transactionId)
        {
            return _storage.Values.FirstOrDefault(a => a.TransactionId == transactionId);
        }
    }

    // Unit of Work pattern for coordinated operations
    public class UnitOfWork
    {
        public UserRepository Users { get; }
        public AccountRepository Accounts { get; }
        public TransactionRepository Transactions { get; }
        public TransactionAnalysisRepository Analyses { get; }

        public UnitOfWork()
        {
            Users = new UserRepository();
            Accounts = new AccountRepository();
            Transactions = new TransactionRepository();
            Analyses = new TransactionAnalysisRepository();
        }
    }
}
