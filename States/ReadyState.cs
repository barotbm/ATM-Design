using ATMDesign.Models;

namespace ATMDesign.States;

/// <summary>
/// Ready state - Initial state when ATM is waiting for a card
/// </summary>
public class ReadyState : IATMState
{
    private readonly ATMContext _context;

    public ReadyState(ATMContext context)
    {
        _context = context;
    }

    public async Task<TransactionResult> InsertCard(Card card)
    {
        if (card == null)
        {
            return new TransactionResult(false, "Invalid card");
        }

        if (card.IsExpired())
        {
            return new TransactionResult(false, "Card has expired");
        }

        _context.CurrentCard = card;
        _context.SetState(new CardInsertedState(_context));
        
        return await Task.FromResult(
            new TransactionResult(true, "Card accepted. Please enter your PIN."));
    }

    public Task<TransactionResult> EnterPin(string pin)
    {
        return Task.FromResult(
            new TransactionResult(false, "Please insert card first"));
    }

    public Task<TransactionResult> WithdrawCash(decimal amount)
    {
        return Task.FromResult(
            new TransactionResult(false, "Please insert card first"));
    }

    public Task<TransactionResult> DepositCash(decimal amount)
    {
        return Task.FromResult(
            new TransactionResult(false, "Please insert card first"));
    }

    public Task<TransactionResult> EjectCard()
    {
        return Task.FromResult(
            new TransactionResult(false, "No card to eject"));
    }

    public string GetStateName() => "Ready";
}
