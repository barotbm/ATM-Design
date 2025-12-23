using ATMDesign.Models;

namespace ATMDesign.States;

/// <summary>
/// PIN Verified state - User authenticated, can perform transactions
/// </summary>
public class PinVerifiedState : IATMState
{
    private readonly ATMContext _context;

    public PinVerifiedState(ATMContext context)
    {
        _context = context;
    }

    public Task<TransactionResult> InsertCard(Card card)
    {
        return Task.FromResult(
            new TransactionResult(false, "Card already inserted"));
    }

    public Task<TransactionResult> EnterPin(string pin)
    {
        return Task.FromResult(
            new TransactionResult(false, "Already authenticated"));
    }

    public async Task<TransactionResult> WithdrawCash(decimal amount)
    {
        if (amount <= 0)
        {
            return new TransactionResult(false, "Invalid withdrawal amount");
        }

        if (amount % 10 != 0)
        {
            return new TransactionResult(false, 
                "Amount must be in multiples of 10");
        }

        // Transition to transaction state
        _context.SetState(new TransactionState(_context));
        return await _context.CurrentState.WithdrawCash(amount);
    }

    public async Task<TransactionResult> DepositCash(decimal amount)
    {
        if (amount <= 0)
        {
            return new TransactionResult(false, "Invalid deposit amount");
        }

        // Transition to transaction state
        _context.SetState(new TransactionState(_context));
        return await _context.CurrentState.DepositCash(amount);
    }

    public async Task<TransactionResult> EjectCard()
    {
        _context.CurrentCard = null;
        _context.CurrentAccount = null;
        _context.SetState(new ReadyState(_context));
        return await Task.FromResult(
            new TransactionResult(true, "Thank you for using our ATM. Card ejected."));
    }

    public string GetStateName() => "PinVerified";
}
