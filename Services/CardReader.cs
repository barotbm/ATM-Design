using ATMDesign.Models;

namespace ATMDesign.Services;

/// <summary>
/// Handles physical card reading operations
/// Simulates hardware interaction for card insertion/ejection
/// </summary>
public class CardReader : ICardReader
{
    private Card? _currentCard;
    private bool _isCardInserted;

    /// <summary>
    /// Simulates reading card data from magnetic stripe or chip
    /// </summary>
    public async Task<Card?> ReadCardAsync()
    {
        if (!_isCardInserted)
        {
            return null;
        }

        // Simulate card reading delay
        await Task.Delay(300);

        Console.WriteLine($"[CARD READER] Reading card: {_currentCard?.CardNumber}");
        return _currentCard;
    }

    /// <summary>
    /// Simulates accepting a card into the reader
    /// </summary>
    public async Task<bool> AcceptCardAsync(Card card)
    {
        if (_isCardInserted)
        {
            Console.WriteLine("[CARD READER] Card slot occupied");
            return false;
        }

        // Simulate card insertion delay
        await Task.Delay(200);

        _currentCard = card;
        _isCardInserted = true;
        Console.WriteLine($"[CARD READER] Card accepted: {card.CardNumber}");
        return true;
    }

    /// <summary>
    /// Simulates ejecting the card from the reader
    /// </summary>
    public async Task<bool> EjectCardAsync()
    {
        if (!_isCardInserted)
        {
            return false;
        }

        // Simulate card ejection delay
        await Task.Delay(200);

        Console.WriteLine($"[CARD READER] Ejecting card: {_currentCard?.CardNumber}");
        _currentCard = null;
        _isCardInserted = false;
        return true;
    }

    /// <summary>
    /// Checks if a card is currently inserted
    /// </summary>
    public bool IsCardInserted() => _isCardInserted;

    /// <summary>
    /// Gets the currently inserted card
    /// </summary>
    public Card? GetCurrentCard() => _currentCard;
}

/// <summary>
/// Interface for card reader operations
/// </summary>
public interface ICardReader
{
    Task<Card?> ReadCardAsync();
    Task<bool> AcceptCardAsync(Card card);
    Task<bool> EjectCardAsync();
    bool IsCardInserted();
    Card? GetCurrentCard();
}
