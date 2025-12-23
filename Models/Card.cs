namespace ATMDesign.Models;

/// <summary>
/// Represents an ATM card with immutable properties
/// </summary>
public record Card(
    string CardNumber,
    string PIN,
    DateTime ExpiryDate,
    string AccountNumber
)
{
    /// <summary>
    /// Validates if the card is expired
    /// </summary>
    public bool IsExpired() => DateTime.Now > ExpiryDate;

    /// <summary>
    /// Validates the provided PIN against the card's PIN
    /// </summary>
    public bool ValidatePin(string pin) => PIN == pin;
}
