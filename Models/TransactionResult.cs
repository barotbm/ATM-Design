namespace ATMDesign.Models;

/// <summary>
/// Represents the result of an ATM transaction
/// </summary>
public record TransactionResult(
    bool Success,
    string Message,
    decimal? Amount = null,
    decimal? RemainingBalance = null
);
