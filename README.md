# Fraud Detection System

A small, educational .NET application demonstrating a modular, object-oriented design for transaction fraud detection. The project includes domain models, repositories, observers, services, state management, and pluggable risk strategies to analyze transactions and decide whether to accept, flag as suspicious, or block them.

## Key Features

- Domain-driven design with clear separation of responsibilities.
- In-memory repositories and a Unit of Work pattern for simple data management.
- Observers and services to process and react to transaction events.
- Strategy-based risk evaluation allowing multiple risk rules to be combined.
- Simple console application (`Program.cs`) demonstrating usage and several test scenarios.

## Architecture Overview

The project is organized to reflect common enterprise patterns:

- Domain: models such as `User`, `Account`, and `Transaction` representing core entities.
- Data: in-memory repositories and a `UnitOfWork` abstraction that groups repositories and simplifies data access in examples.
- Services: main business logic for fraud analysis lives here (e.g. `FraudServices` / `FraudDetectionFacade`).
- Observers: components that subscribe to transaction processing events (e.g. logging, metrics, or follow-up actions).
- Strategies: individual risk calculation rules (for example: high amount rule, foreign country rule, odd-timing rule).
- States: transaction state machine definitions and utilities.

This separation keeps the code modular, easy to extend, and straightforward to replace with real databases or external services.

## Folder Structure

(Important files and responsibilities)

- `Program.cs` — console application entry point with example scenarios and an integrated demo flow.
- `Data/Repositories.cs` — repository implementations and `UnitOfWork` (in-memory for demo).
- `Domain/User.cs` — `User` entity and related domain logic.
- `Domain/Transaction.cs` — `Transaction` entity plus timestamps and relations.
- `Observers/TransactionObservers.cs` — observers that react to transaction processing.
- `Services/FraudServices.cs` — main fraud detection facade and coordination logic.
- `Strategies/RiskStrategies.cs` — pluggable risk calculation rules and combinators.
- `States/TransactionStates.cs` — transaction states and transition helpers.

> Note: Some files are intentionally simple or implemented as in-memory demos — replace with persistent storage and robust implementations for production use.

## Requirements

- .NET 8 SDK (the solution uses `global.json` pinned to a specific SDK version). You can download it from https://dotnet.microsoft.com.
- A terminal/PowerShell on Windows (the repository roots are set up for a typical .NET CLI workflow).

## Build & Run

From the solution root (where `FraudDetectionSystem.sln` is located) you can build and run the console demo:

1. Build the solution:

   dotnet build

2. Run the FraudDetectionSystem project directly:

   dotnet run --project FraudDetectionSystem\FraudDetectionSystem.csproj

The console app will create a sample user and account and then run a few predefined transaction scenarios (low risk, medium risk, foreign transaction, and a multi-risk suspicious transaction). The program writes a final summary with decision distribution and details.

## Example Scenarios (as implemented in `Program.cs`)

- Scenario 1 — Normal small transaction (expected: ACCEPTED)
- Scenario 2 — Very large amount (expected: SUSPICIOUS or BLOCKED based on configured thresholds)
- Scenario 3 — Transaction from a high-risk foreign country (expected: SUSPICIOUS)
- Scenario 4 — Very large amount + odd time + foreign country (expected: BLOCKED)

These examples are useful to understand how rules combine into a final risk score and decision.

