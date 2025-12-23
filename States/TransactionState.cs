using ATMDesign.Models;

namespace ATMDesign.States;

/// <summary>
/// Transaction state - Processing a transaction (withdrawal/deposit)
/// </summary>
public class TransactionState : IATMState
{
    private readonly ATMContext _context;

    public TransactionState(ATMContext context)
    {
        _context = context;
    }

    public Task<TransactionResult> InsertCard(Card card)
    {
        return Task.FromResult(
            new TransactionResult(false, "Transaction in progress"));
    }

    public Task<TransactionResult> EnterPin(string pin)
    {
        return Task.FromResult(
            new TransactionResult(false, "Transaction in progress"));
    }

    public async Task<TransactionResult> WithdrawCash(decimal amount)
    {
        if (_context.CurrentAccount == null)
        {
            _context.SetState(new ReadyState(_context));
            return new TransactionResult(false, "No account loaded");
        }

        // Step 1: Check account balance
        if (!_context.CurrentAccount.HasSufficientFunds(amount))
        {
            _context.SetState(new PinVerifiedState(_context));
            return new TransactionResult(false, 
                $"Insufficient funds. Available balance: ${_context.CurrentAccount.Balance:F2}");
        }

        // Step 2: Check ATM cash availability
        if (!_context.CashDispenser.HasSufficientCash(amount))
        {
            _context.SetState(new PinVerifiedState(_context));
            return new TransactionResult(false, 
                "ATM has insufficient cash. Please try a smaller amount.");
        }

        // Step 3: Authorize transaction with bank
        var authorized = await _context.BankService.AuthorizeTransactionAsync(
            _context.CurrentAccount.AccountNumber, amount, "WITHDRAWAL");

        if (!authorized)
        {
            _context.SetState(new PinVerifiedState(_context));
            return new TransactionResult(false, 
                "Transaction denied by bank");
        }

        // Step 4: Dispense cash
        var dispensed = _context.CashDispenser.DispenseCash(amount);
        if (!dispensed)
        {
            _context.SetState(new PinVerifiedState(_context));
            return new TransactionResult(false, 
                "Unable to dispense cash. Transaction cancelled.");
        }

        // Step 5: Update account balance
        _context.CurrentAccount.Withdraw(amount);
        await _context.BankService.UpdateBalanceAsync(
            _context.CurrentAccount.AccountNumber, _context.CurrentAccount.Balance);

        // Return to authenticated state
        _context.SetState(new PinVerifiedState(_context));

        return new TransactionResult(true, 
            $"Withdrawal successful. Please take your cash.",
            amount,
            _context.CurrentAccount.Balance);
    }

    public async Task<TransactionResult> DepositCash(decimal amount)
    {
        if (_context.CurrentAccount == null)
        {
            _context.SetState(new ReadyState(_context));
            return new TransactionResult(false, "No account loaded");
        }

        // Accept deposit
        _context.CashDispenser.AcceptCash(amount);

        // Update account balance
        _context.CurrentAccount.Deposit(amount);
        await _context.BankService.UpdateBalanceAsync(
            _context.CurrentAccount.AccountNumber, _context.CurrentAccount.Balance);

        // Authorize with bank
        await _context.BankService.AuthorizeTransactionAsync(
            _context.CurrentAccount.AccountNumber, amount, "DEPOSIT");

        // Return to authenticated state
        _context.SetState(new PinVerifiedState(_context));

        return new TransactionResult(true, 
            $"Deposit successful.",
            amount,
            _context.CurrentAccount.Balance);
    }

    public async Task<TransactionResult> EjectCard()
    {
        _context.CurrentCard = null;
        _context.CurrentAccount = null;
        _context.SetState(new ReadyState(_context));
        return await Task.FromResult(
            new TransactionResult(true, "Card ejected"));
    }

    public string GetStateName() => "Transaction";
}
