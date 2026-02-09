using System;
using FraudDetectionSystem.Services;
using FraudDetectionSystem.Domain;
using FraudDetectionSystem.Data;

namespace FraudDetectionSystem
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== FRAUD DETECTION SYSTEM ===");

            var unitOfWork = new UnitOfWork();
            var fraudDetection = new FraudDetectionFacade();

            // Create test user
            var user = new User
            {
                FirstName = "Jan",
                LastName = "Kowalski",
                Email = "jan.kowalski@example.com"
            };
            unitOfWork.Users.Add(user);
            Console.WriteLine($"✓ Created user: {user.FirstName} {user.LastName}");

            // Create account
            var account = new Account
            {
                AccountNumber = "PL12345678901234567890",
                Balance = 50000m,
                Country = "Poland",
                UserId = user.Id,
                User = user
            };
            unitOfWork.Accounts.Add(account);
            user.Accounts.Add(account);
            Console.WriteLine($"✓ Created account: {account.AccountNumber}");
            Console.WriteLine($"  Balance: {account.Balance:C}, Country: {account.Country}\n");

            // Test scenarios
            Console.WriteLine("═══════════════════════════════════════════════════════");
            Console.WriteLine("SCENARIO 1: Normal Transaction (Low Risk)");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            ProcessTestTransaction(
                fraudDetection, account, unitOfWork,
                500m, "Poland", "Grocery shopping"
            );

            Console.WriteLine("\n═══════════════════════════════════════════════════════");
            Console.WriteLine("SCENARIO 2: High Amount Transaction (Medium Risk)");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            ProcessTestTransaction(
                fraudDetection, account, unitOfWork,
                45000m, "Poland", "Car purchase"
            );

            Console.WriteLine("\n═══════════════════════════════════════════════════════");
            Console.WriteLine("SCENARIO 3: Foreign Transaction (Medium-High Risk)");
            Console.WriteLine("═══════════════════════════════════════════════════════");
            ProcessTestTransaction(
                fraudDetection, account, unitOfWork,
                5000m, "Nigeria", "Online purchase"
            );

            Console.WriteLine("\n═══════════════════════════════════════════════════════");
            Console.WriteLine("SCENARIO 4: Multiple Risk Factors (High Risk)");
            Console.WriteLine("═══════════════════════════════════════════════════════");

            var suspiciousTransaction = new Transaction
            {
                Amount = 6000000m,
                Location = "Russia",
                Description = "Cash withdrawal",
                AccountId = account.Id,
                Account = account,
                Timestamp = DateTime.UtcNow.Date.AddHours(3) // 3 AM
            };

            unitOfWork.Transactions.Add(suspiciousTransaction);
            account.Transactions.Add(suspiciousTransaction);

            var analysis = fraudDetection.ProcessTransaction(suspiciousTransaction, account);
            analysis.Transaction = suspiciousTransaction;
            unitOfWork.Analyses.Add(analysis);

            // Display comprehensive summary
            Console.WriteLine("\n\n╔═══════════════════════════════════════════════════════╗");
            Console.WriteLine("║           FINAL ANALYSIS SUMMARY                      ║");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝");

            var allAnalyses = unitOfWork.Analyses.GetAll().ToList();

            Console.WriteLine($"\nTotal Transactions Analyzed: {allAnalyses.Count}");
            Console.WriteLine($"Account Balance: {account.Balance:C}");
            Console.WriteLine($"Account Age: {(DateTime.UtcNow - account.CreatedAt).TotalDays:F0} days\n");

            var acceptedCount = allAnalyses.Count(a => a.Decision == "ACCEPTED");
            var suspiciousCount = allAnalyses.Count(a => a.Decision == "SUSPICIOUS");
            var blockedCount = allAnalyses.Count(a => a.Decision == "BLOCKED");

            Console.WriteLine("Decision Distribution:");
            Console.WriteLine($"  ACCEPTED:   {acceptedCount}");
            Console.WriteLine($"  SUSPICIOUS: {suspiciousCount}");
            Console.WriteLine($"  BLOCKED:    {blockedCount}\n");

            Console.WriteLine("─────────────────────────────────────────────────────────");
            Console.WriteLine("Transaction Details:");
            Console.WriteLine("─────────────────────────────────────────────────────────");

            foreach (var a in allAnalyses)
            {
                var transaction = unitOfWork.Transactions.GetById(a.TransactionId);
                Console.WriteLine($"\n[Transaction #{transaction.Id}]");
                Console.WriteLine($"  Amount:      {transaction.Amount:C}");
                Console.WriteLine($"  Location:    {transaction.Location}");
                Console.WriteLine($"  Description: {transaction.Description}");
                Console.WriteLine($"  Time:        {transaction.Timestamp:yyyy-MM-dd HH:mm:ss}");
                Console.WriteLine($"  Risk Score:  {a.RiskScore:F3}");
                Console.WriteLine($"  Decision:    {GetDecisionWithIcon(a.Decision)}");
            }
            
        }

        static void ProcessTestTransaction(
            FraudDetectionFacade fraudDetection,
            Account account,
            UnitOfWork unitOfWork,
            decimal amount,
            string location,
            string description)
        {
            var transaction = new Transaction
            {
                Amount = amount,
                Location = location,
                Description = description,
                AccountId = account.Id,
                Account = account
            };

            unitOfWork.Transactions.Add(transaction);
            account.Transactions.Add(transaction);

            var analysis = fraudDetection.ProcessTransaction(transaction, account);
            analysis.Transaction = transaction;
            unitOfWork.Analyses.Add(analysis);
        }

        static string GetDecisionWithIcon(string decision)
        {
            return decision switch
            {
                "ACCEPTED" => " ACCEPTED",
                "SUSPICIOUS" => " SUSPICIOUS",
                "BLOCKED" => " BLOCKED",
                _ => decision
            };
        }
    }
}