using ATMDesign.Models;
using ATMDesign.Services;
using ATMDesign.States;

namespace ATMDesign;

/// <summary>
/// ATM Context - Main class that coordinates all ATM operations
/// Maintains current state and delegates operations to the active state
/// </summary>
public class ATMContext
{
    // State
    public IATMState CurrentState { get; private set; }

    // Services (Dependency Injection ready)
    public IBankService BankService { get; }
    public ICashDispenser CashDispenser { get; }
    public ICardReader CardReader { get; }

    // Current session data
    public Card? CurrentCard { get; set; }
    public Account? CurrentAccount { get; set; }

    public string AtmId { get; }
    public string Location { get; }

    /// <summary>
    /// Constructor with dependency injection
    /// </summary>
    public ATMContext(
        IBankService bankService,
        ICashDispenser cashDispenser,
        ICardReader cardReader,
        string atmId = "ATM001",
        string location = "Main Street Branch")
    {
        BankService = bankService ?? throw new ArgumentNullException(nameof(bankService));
        CashDispenser = cashDispenser ?? throw new ArgumentNullException(nameof(cashDispenser));
        CardReader = cardReader ?? throw new ArgumentNullException(nameof(cardReader));

        AtmId = atmId;
        Location = location;

        // Initialize to Ready state
        CurrentState = new ReadyState(this);

        Console.WriteLine($"[ATM {AtmId}] Initialized at {Location}");
        Console.WriteLine($"[ATM {AtmId}] Available cash: ${CashDispenser.TotalCash:F2}");
    }

    /// <summary>
    /// Sets the current state
    /// </summary>
    public void SetState(IATMState state)
    {
        var previousState = CurrentState?.GetStateName() ?? "None";
        CurrentState = state;
        Console.WriteLine($"[ATM {AtmId}] State transition: {previousState} -> {state.GetStateName()}");
    }

    /// <summary>
    /// Inserts a card into the ATM
    /// </summary>
    public async Task<TransactionResult> InsertCard(Card card)
    {
        Console.WriteLine($"\n[ATM {AtmId}] User inserting card: {card.CardNumber}");
        await CardReader.AcceptCardAsync(card);
        return await CurrentState.InsertCard(card);
    }

    /// <summary>
    /// Enters PIN for authentication
    /// </summary>
    public async Task<TransactionResult> EnterPin(string pin)
    {
        Console.WriteLine($"[ATM {AtmId}] User entering PIN");
        return await CurrentState.EnterPin(pin);
    }

    /// <summary>
    /// Withdraws cash from account
    /// </summary>
    public async Task<TransactionResult> WithdrawCash(decimal amount)
    {
        Console.WriteLine($"[ATM {AtmId}] User requesting withdrawal: ${amount:F2}");
        return await CurrentState.WithdrawCash(amount);
    }

    /// <summary>
    /// Deposits cash into account
    /// </summary>
    public async Task<TransactionResult> DepositCash(decimal amount)
    {
        Console.WriteLine($"[ATM {AtmId}] User requesting deposit: ${amount:F2}");
        return await CurrentState.DepositCash(amount);
    }

    /// <summary>
    /// Ejects the card from the ATM
    /// </summary>
    public async Task<TransactionResult> EjectCard()
    {
        Console.WriteLine($"[ATM {AtmId}] User requesting card ejection");
        var result = await CurrentState.EjectCard();
        if (result.Success)
        {
            await CardReader.EjectCardAsync();
        }
        return result;
    }

    /// <summary>
    /// Gets current balance (if authenticated)
    /// </summary>
    public async Task<TransactionResult> CheckBalance()
    {
        if (CurrentAccount == null)
        {
            return new TransactionResult(false, "Not authenticated");
        }

        // Refresh from bank
        var account = await BankService.GetAccountAsync(CurrentAccount.AccountNumber);
        if (account != null)
        {
            CurrentAccount = account;
        }

        return new TransactionResult(
            true,
            $"Current balance: ${CurrentAccount.Balance:F2}",
            RemainingBalance: CurrentAccount.Balance);
    }

    /// <summary>
    /// Gets current ATM status
    /// </summary>
    public string GetStatus()
    {
        return $"ATM {AtmId} - {Location}\n" +
               $"State: {CurrentState.GetStateName()}\n" +
               $"Available Cash: ${CashDispenser.TotalCash:F2}\n" +
               $"Card Inserted: {CardReader.IsCardInserted()}";
    }
}
