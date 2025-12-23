namespace ATMDesign.Models;

/// <summary>
/// Represents a bank account with balance information
/// </summary>
public record Account(
    string AccountNumber,
    decimal Balance,
    string AccountHolderName
)
{
    /// <summary>
    /// Current balance of the account (mutable for updates)
    /// </summary>
    public decimal Balance { get; set; } = Balance;

    /// <summary>
    /// Checks if the account has sufficient funds for withdrawal
    /// </summary>
    public bool HasSufficientFunds(decimal amount) => Balance >= amount;

    /// <summary>
    /// Withdraws the specified amount from the account
    /// </summary>
    public bool Withdraw(decimal amount)
    {
        if (!HasSufficientFunds(amount))
            return false;

        Balance -= amount;
        return true;
    }

    /// <summary>
    /// Deposits the specified amount to the account
    /// </summary>
    public void Deposit(decimal amount)
    {
        Balance += amount;
    }
}
