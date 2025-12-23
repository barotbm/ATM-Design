using ATMDesign.Models;

namespace ATMDesign.States;

/// <summary>
/// Defines the contract for all ATM states
/// </summary>
public interface IATMState
{
    /// <summary>
    /// Handles card insertion into the ATM
    /// </summary>
    Task<TransactionResult> InsertCard(Card card);

    /// <summary>
    /// Handles PIN entry for authentication
    /// </summary>
    Task<TransactionResult> EnterPin(string pin);

    /// <summary>
    /// Handles cash withdrawal request
    /// </summary>
    Task<TransactionResult> WithdrawCash(decimal amount);

    /// <summary>
    /// Handles cash deposit request
    /// </summary>
    Task<TransactionResult> DepositCash(decimal amount);

    /// <summary>
    /// Handles card ejection from the ATM
    /// </summary>
    Task<TransactionResult> EjectCard();

    /// <summary>
    /// Returns the name of the current state
    /// </summary>
    string GetStateName();
}
