# ATM System Design - State Design Pattern

A comprehensive C# .NET implementation of an Automated Teller Machine (ATM) system following Object-Oriented Design principles and the State Design Pattern.

## 🏗️ Architecture

### State Design Pattern Implementation

The system uses the **State Design Pattern** to manage ATM behavior across different states:

- **ReadyState**: Initial state, waiting for card insertion
- **CardInsertedState**: Card inserted, waiting for PIN entry
- **PinVerifiedState**: PIN authenticated, ready for transactions
- **TransactionState**: Processing withdrawal/deposit operations

### Key Components

#### 1. **Models** (C# Records)
- `Card`: Immutable card data (CardNumber, PIN, ExpiryDate, AccountNumber)
- `Account`: Account information with balance tracking
- `TransactionResult`: Result object for operation feedback

#### 2. **States**
- `IATMState`: Interface defining state contract
  - `InsertCard(Card card)`
  - `EnterPin(string pin)`
  - `WithdrawCash(decimal amount)`
  - `DepositCash(decimal amount)`
  - `EjectCard()`

#### 3. **Services** (Dependency Injection Ready)
- `BankService`: Mocked banking service for authentication and authorization
- `CashDispenser`: Manages physical cash inventory and dispensing logic
- `CardReader`: Simulates hardware card reading operations

#### 4. **ATMContext**
Main orchestrator that:
- Maintains current state
- Coordinates state transitions
- Delegates operations to active state
- Manages current session (Card, Account)

## 🔄 Withdrawal Flow

The `WithdrawCash` operation follows a comprehensive validation flow:

1. **Balance Validation**: Check if account has sufficient funds
2. **Cash Availability**: Verify ATM has enough physical cash
3. **Bank Authorization**: Request transaction approval from bank service
4. **Cash Dispensing**: Calculate and dispense bills using greedy algorithm
5. **Balance Update**: Update account balance locally and with bank

## ✨ Modern .NET Features

- **C# Records**: Immutable data models with concise syntax
- **Async/Await**: Task-based asynchronous patterns for bank communication
- **Nullable Reference Types**: Enhanced null safety
- **Dependency Injection**: Services injected via constructor (DI-ready)
- **.NET 8.0**: Latest framework features

## 🚀 Usage Example

```csharp
// Initialize services
var bankService = new BankService();
var cashDispenser = new CashDispenser(initialCash: 100000m);
var cardReader = new CardReader();

// Create ATM instance
var atm = new ATMContext(
    bankService,
    cashDispenser,
    cardReader,
    atmId: "ATM001",
    location: "Main Street Branch");

// Create card
var card = new Card(
    CardNumber: "1234567890",
    PIN: "1234",
    ExpiryDate: DateTime.Now.AddYears(2),
    AccountNumber: "1234567890");

// Perform operations
await atm.InsertCard(card);
await atm.EnterPin("1234");
await atm.CheckBalance();
await atm.WithdrawCash(200m);
await atm.EjectCard();
```

## 🎯 Design Principles

### SOLID Principles
- **Single Responsibility**: Each class has one clear purpose
- **Open/Closed**: States can be extended without modifying existing code
- **Liskov Substitution**: All states implement `IATMState`
- **Interface Segregation**: Focused interfaces for services
- **Dependency Inversion**: Depends on abstractions (interfaces)

### Design Patterns
- **State Pattern**: Manages ATM behavior across different states
- **Strategy Pattern**: CashDispenser uses greedy algorithm for bill distribution
- **Dependency Injection**: Services injected, not created internally

## 📂 Project Structure

```
ATM-Design/
├── Models/
│   ├── Card.cs
│   ├── Account.cs
│   └── TransactionResult.cs
├── States/
│   ├── IATMState.cs
│   ├── ReadyState.cs
│   ├── CardInsertedState.cs
│   ├── PinVerifiedState.cs
│   └── TransactionState.cs
├── Services/
│   ├── BankService.cs
│   ├── CashDispenser.cs
│   └── CardReader.cs
├── ATMContext.cs
└── Program.cs
```

## 🔒 Security Features

- PIN validation with maximum attempt limits (3 attempts)
- Card expiry checking
- Daily withdrawal limits ($1,000)
- Daily deposit limits ($10,000)
- Thread-safe cash dispensing operations

## 🧪 Running the Demo

```bash
dotnet run
```

The demo includes four scenarios:
1. **Successful Withdrawal**: Complete withdrawal flow
2. **Insufficient Funds**: Handling balance limitations
3. **Cash Deposit**: Deposit transaction flow
4. **Invalid PIN**: Security handling with max attempts

## 📊 Sample Output

```
[ATM ATM001] Initialized at Main Street Branch
[ATM ATM001] Available cash: $100,000.00

SCENARIO 1: Successful Withdrawal
[ATM ATM001] User inserting card: 1234567890
[CARD READER] Card accepted: 1234567890
[ATM ATM001] State transition: Ready -> CardInserted
>>> Card accepted. Please enter your PIN.

[ATM ATM001] User entering PIN
[BANK] Account 1234567890 balance updated to $5,000.00
[ATM ATM001] State transition: CardInserted -> PinVerified
>>> PIN verified. Welcome, John Doe!

[ATM ATM001] User requesting withdrawal: $200.00
[ATM ATM001] State transition: PinVerified -> Transaction
[DISPENSER] Dispensed $200.00
  - 2 x $100 bill(s)
[DISPENSER] Remaining cash: $99,800.00
>>> Withdrawal successful. Please take your cash.
    Amount: $200.00
    Remaining Balance: $4,800.00
```

## 🛠️ Technologies

- **.NET 8.0**
- **C# 12**
- **Async/Await**
- **Records & Pattern Matching**
- **Dependency Injection Ready**

## 📝 License

This is a demonstration project for educational purposes.

---

**Designed following ByteByteGo's Object-Oriented Design principles**
