using ATMDesign.Models;

namespace ATMDesign.States;

/// <summary>
/// Card Inserted state - Card has been inserted, waiting for PIN
/// </summary>
public class CardInsertedState : IATMState
{
    private readonly ATMContext _context;
    private int _pinAttempts = 0;
    private const int MaxPinAttempts = 3;

    public CardInsertedState(ATMContext context)
    {
        _context = context;
    }

    public Task<TransactionResult> InsertCard(Card card)
    {
        return Task.FromResult(
            new TransactionResult(false, "Card already inserted"));
    }

    public async Task<TransactionResult> EnterPin(string pin)
    {
        if (_context.CurrentCard == null)
        {
            _context.SetState(new ReadyState(_context));
            return new TransactionResult(false, "No card inserted");
        }

        _pinAttempts++;

        // Validate PIN with bank service
        var account = await _context.BankService.ValidatePinAsync(
            _context.CurrentCard.AccountNumber, pin);

        if (account != null)
        {
            _context.CurrentAccount = account;
            _context.SetState(new PinVerifiedState(_context));
            return new TransactionResult(true, 
                $"PIN verified. Welcome, {account.AccountHolderName}!");
        }

        if (_pinAttempts >= MaxPinAttempts)
        {
            _context.CurrentCard = null;
            _context.SetState(new ReadyState(_context));
            return new TransactionResult(false, 
                "Maximum PIN attempts exceeded. Card ejected.");
        }

        return new TransactionResult(false, 
            $"Invalid PIN. Attempts remaining: {MaxPinAttempts - _pinAttempts}");
    }

    public Task<TransactionResult> WithdrawCash(decimal amount)
    {
        return Task.FromResult(
            new TransactionResult(false, "Please enter PIN first"));
    }

    public Task<TransactionResult> DepositCash(decimal amount)
    {
        return Task.FromResult(
            new TransactionResult(false, "Please enter PIN first"));
    }

    public async Task<TransactionResult> EjectCard()
    {
        _context.CurrentCard = null;
        _context.SetState(new ReadyState(_context));
        return await Task.FromResult(
            new TransactionResult(true, "Card ejected"));
    }

    public string GetStateName() => "CardInserted";
}
