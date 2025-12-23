using ATMDesign.Models;

namespace ATMDesign.Services;

/// <summary>
/// Mocked bank service for PIN validation and transaction authorization
/// Simulates communication with a remote banking system
/// </summary>
public class BankService : IBankService
{
    private readonly Dictionary<string, Account> _accounts;

    public BankService()
    {
        // Initialize with some mock accounts
        _accounts = new Dictionary<string, Account>
        {
            ["1234567890"] = new Account("1234567890", 5000m, "John Doe"),
            ["0987654321"] = new Account("0987654321", 10000m, "Jane Smith"),
            ["1111222233"] = new Account("1111222233", 2500m, "Bob Johnson")
        };
    }

    /// <summary>
    /// Validates PIN and returns account if successful
    /// </summary>
    public async Task<Account?> ValidatePinAsync(string accountNumber, string pin)
    {
        // Simulate network delay
        await Task.Delay(500);

        if (!_accounts.ContainsKey(accountNumber))
        {
            return null;
        }

        // In real implementation, PIN would be validated against secure storage
        // For this mock, we'll accept any 4-digit PIN
        if (pin.Length == 4 && int.TryParse(pin, out _))
        {
            return _accounts[accountNumber];
        }

        return null;
    }

    /// <summary>
    /// Authorizes a transaction with the bank
    /// </summary>
    public async Task<bool> AuthorizeTransactionAsync(
        string accountNumber, 
        decimal amount, 
        string transactionType)
    {
        // Simulate network delay
        await Task.Delay(300);

        if (!_accounts.ContainsKey(accountNumber))
        {
            return false;
        }

        var account = _accounts[accountNumber];

        // Additional business rules can be applied here
        if (transactionType == "WITHDRAWAL")
        {
            // Check daily withdrawal limit
            const decimal DailyLimit = 1000m;
            if (amount > DailyLimit)
            {
                return false;
            }

            return account.HasSufficientFunds(amount);
        }

        if (transactionType == "DEPOSIT")
        {
            // Check daily deposit limit
            const decimal DailyDepositLimit = 10000m;
            return amount <= DailyDepositLimit;
        }

        return false;
    }

    /// <summary>
    /// Updates account balance in the bank system
    /// </summary>
    public async Task<bool> UpdateBalanceAsync(string accountNumber, decimal newBalance)
    {
        // Simulate network delay
        await Task.Delay(200);

        if (!_accounts.ContainsKey(accountNumber))
        {
            return false;
        }

        var account = _accounts[accountNumber];
        account.Balance = newBalance;
        
        // Log transaction (in real system, this would be persisted)
        Console.WriteLine($"[BANK] Account {accountNumber} balance updated to ${newBalance:F2}");
        
        return true;
    }

    /// <summary>
    /// Gets account information
    /// </summary>
    public async Task<Account?> GetAccountAsync(string accountNumber)
    {
        await Task.Delay(100);
        return _accounts.ContainsKey(accountNumber) ? _accounts[accountNumber] : null;
    }
}

/// <summary>
/// Interface for bank service operations
/// </summary>
public interface IBankService
{
    Task<Account?> ValidatePinAsync(string accountNumber, string pin);
    Task<bool> AuthorizeTransactionAsync(string accountNumber, decimal amount, string transactionType);
    Task<bool> UpdateBalanceAsync(string accountNumber, decimal newBalance);
    Task<Account?> GetAccountAsync(string accountNumber);
}
