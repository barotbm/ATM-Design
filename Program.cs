using ATMDesign;
using ATMDesign.Models;
using ATMDesign.Services;

namespace ATMDesign;

/// <summary>
/// Demonstration program showing ATM system in action
/// </summary>
class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("=".PadRight(60, '='));
        Console.WriteLine("ATM System - State Design Pattern Demo");
        Console.WriteLine("=".PadRight(60, '='));
        Console.WriteLine();

        // Initialize services (Dependency Injection ready)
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

        Console.WriteLine();
        Console.WriteLine(atm.GetStatus());
        Console.WriteLine();

        // Scenario 1: Successful withdrawal
        await DemoSuccessfulWithdrawal(atm);

        Console.WriteLine("\n" + "=".PadRight(60, '=') + "\n");

        // Scenario 2: Failed withdrawal (insufficient funds)
        await DemoInsufficientFunds(atm);

        Console.WriteLine("\n" + "=".PadRight(60, '=') + "\n");

        // Scenario 3: Deposit transaction
        await DemoDeposit(atm);

        Console.WriteLine("\n" + "=".PadRight(60, '=') + "\n");

        // Scenario 4: Invalid PIN attempts
        await DemoInvalidPin(atm);

        Console.WriteLine("\n" + "=".PadRight(60, '='));
        Console.WriteLine("Demo completed!");
        Console.WriteLine("=".PadRight(60, '='));
    }

    /// <summary>
    /// Demonstrates a successful withdrawal flow
    /// </summary>
    static async Task DemoSuccessfulWithdrawal(ATMContext atm)
    {
        Console.WriteLine("SCENARIO 1: Successful Withdrawal");
        Console.WriteLine("-".PadRight(60, '-'));

        // Create a card
        var card = new Card(
            CardNumber: "1234567890",
            PIN: "1234",
            ExpiryDate: DateTime.Now.AddYears(2),
            AccountNumber: "1234567890");

        // Insert card
        var result = await atm.InsertCard(card);
        PrintResult(result);

        // Enter correct PIN
        result = await atm.EnterPin("1234");
        PrintResult(result);

        // Check balance
        result = await atm.CheckBalance();
        PrintResult(result);

        // Withdraw cash
        result = await atm.WithdrawCash(200m);
        PrintResult(result);

        // Check balance again
        result = await atm.CheckBalance();
        PrintResult(result);

        // Eject card
        result = await atm.EjectCard();
        PrintResult(result);
    }

    /// <summary>
    /// Demonstrates withdrawal with insufficient funds
    /// </summary>
    static async Task DemoInsufficientFunds(ATMContext atm)
    {
        Console.WriteLine("SCENARIO 2: Insufficient Funds");
        Console.WriteLine("-".PadRight(60, '-'));

        var card = new Card(
            CardNumber: "1111222233",
            PIN: "5678",
            ExpiryDate: DateTime.Now.AddYears(2),
            AccountNumber: "1111222233");

        var result = await atm.InsertCard(card);
        PrintResult(result);

        result = await atm.EnterPin("5678");
        PrintResult(result);

        result = await atm.CheckBalance();
        PrintResult(result);

        // Try to withdraw more than available
        result = await atm.WithdrawCash(5000m);
        PrintResult(result);

        result = await atm.EjectCard();
        PrintResult(result);
    }

    /// <summary>
    /// Demonstrates a deposit transaction
    /// </summary>
    static async Task DemoDeposit(ATMContext atm)
    {
        Console.WriteLine("SCENARIO 3: Cash Deposit");
        Console.WriteLine("-".PadRight(60, '-'));

        var card = new Card(
            CardNumber: "0987654321",
            PIN: "4321",
            ExpiryDate: DateTime.Now.AddYears(2),
            AccountNumber: "0987654321");

        var result = await atm.InsertCard(card);
        PrintResult(result);

        result = await atm.EnterPin("4321");
        PrintResult(result);

        result = await atm.CheckBalance();
        PrintResult(result);

        // Deposit cash
        result = await atm.DepositCash(500m);
        PrintResult(result);

        result = await atm.CheckBalance();
        PrintResult(result);

        result = await atm.EjectCard();
        PrintResult(result);
    }

    /// <summary>
    /// Demonstrates invalid PIN handling
    /// </summary>
    static async Task DemoInvalidPin(ATMContext atm)
    {
        Console.WriteLine("SCENARIO 4: Invalid PIN Attempts");
        Console.WriteLine("-".PadRight(60, '-'));

        var card = new Card(
            CardNumber: "1234567890",
            PIN: "1234",
            ExpiryDate: DateTime.Now.AddYears(2),
            AccountNumber: "1234567890");

        var result = await atm.InsertCard(card);
        PrintResult(result);

        // Try wrong PIN multiple times
        result = await atm.EnterPin("0000");
        PrintResult(result);

        result = await atm.EnterPin("9999");
        PrintResult(result);

        result = await atm.EnterPin("8888");
        PrintResult(result);

        // Card should be ejected after max attempts
    }

    /// <summary>
    /// Helper method to print transaction results
    /// </summary>
    static void PrintResult(TransactionResult result)
    {
        var color = result.Success ? ConsoleColor.Green : ConsoleColor.Red;
        var originalColor = Console.ForegroundColor;

        Console.ForegroundColor = color;
        Console.WriteLine($">>> {result.Message}");

        if (result.Amount.HasValue)
        {
            Console.WriteLine($"    Amount: ${result.Amount.Value:F2}");
        }

        if (result.RemainingBalance.HasValue)
        {
            Console.WriteLine($"    Remaining Balance: ${result.RemainingBalance.Value:F2}");
        }

        Console.ForegroundColor = originalColor;
        Console.WriteLine();
    }
}
