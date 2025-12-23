namespace ATMDesign.Services;

/// <summary>
/// Manages cash inventory and dispensing logic
/// Tracks physical bills and handles dispensing operations
/// </summary>
public class CashDispenser : ICashDispenser
{
    private readonly Dictionary<int, int> _billInventory;
    private readonly object _lock = new();

    public decimal TotalCash { get; private set; }

    public CashDispenser(decimal initialCash = 100000m)
    {
        // Initialize with standard bill denominations
        _billInventory = new Dictionary<int, int>
        {
            [100] = 200,  // 200 x $100 = $20,000
            [50] = 400,   // 400 x $50 = $20,000
            [20] = 2000,  // 2000 x $20 = $40,000
            [10] = 2000   // 2000 x $10 = $20,000
        };

        TotalCash = CalculateTotalCash();
    }

    /// <summary>
    /// Checks if ATM has sufficient cash for withdrawal
    /// </summary>
    public bool HasSufficientCash(decimal amount)
    {
        lock (_lock)
        {
            return amount <= TotalCash;
        }
    }

    /// <summary>
    /// Dispenses cash and updates inventory
    /// </summary>
    public bool DispenseCash(decimal amount)
    {
        lock (_lock)
        {
            if (!HasSufficientCash(amount))
            {
                return false;
            }

            // Calculate bill distribution
            var billsToDispense = CalculateBillDistribution(amount);
            if (billsToDispense == null)
            {
                return false;
            }

            // Update inventory
            foreach (var (denomination, count) in billsToDispense)
            {
                _billInventory[denomination] -= count;
            }

            TotalCash -= amount;

            // Log dispensing
            Console.WriteLine($"[DISPENSER] Dispensed ${amount:F2}");
            foreach (var (denomination, count) in billsToDispense)
            {
                Console.WriteLine($"  - {count} x ${denomination} bill(s)");
            }
            Console.WriteLine($"[DISPENSER] Remaining cash: ${TotalCash:F2}");

            return true;
        }
    }

    /// <summary>
    /// Accepts cash deposit and updates inventory
    /// </summary>
    public void AcceptCash(decimal amount)
    {
        lock (_lock)
        {
            // In real implementation, physical bill counting would occur
            // For simplicity, assume deposit is in $20 bills
            int billCount = (int)(amount / 20);
            
            if (_billInventory.ContainsKey(20))
            {
                _billInventory[20] += billCount;
            }

            TotalCash += amount;
            Console.WriteLine($"[DISPENSER] Accepted ${amount:F2} deposit");
            Console.WriteLine($"[DISPENSER] Total cash: ${TotalCash:F2}");
        }
    }

    /// <summary>
    /// Gets current inventory status
    /// </summary>
    public Dictionary<int, int> GetInventory()
    {
        lock (_lock)
        {
            return new Dictionary<int, int>(_billInventory);
        }
    }

    /// <summary>
    /// Calculates optimal bill distribution for dispensing
    /// Uses greedy algorithm starting from highest denomination
    /// </summary>
    private Dictionary<int, int>? CalculateBillDistribution(decimal amount)
    {
        var result = new Dictionary<int, int>();
        decimal remaining = amount;

        // Sort denominations in descending order
        var sortedDenominations = _billInventory.Keys.OrderByDescending(d => d).ToList();

        foreach (var denomination in sortedDenominations)
        {
            if (remaining == 0)
                break;

            int availableBills = _billInventory[denomination];
            int neededBills = (int)(remaining / denomination);
            int billsToUse = Math.Min(neededBills, availableBills);

            if (billsToUse > 0)
            {
                result[denomination] = billsToUse;
                remaining -= billsToUse * denomination;
            }
        }

        // If we couldn't dispense exact amount, return null
        if (remaining > 0)
        {
            return null;
        }

        return result;
    }

    /// <summary>
    /// Calculates total cash from inventory
    /// </summary>
    private decimal CalculateTotalCash()
    {
        return _billInventory.Sum(kvp => kvp.Key * kvp.Value);
    }
}

/// <summary>
/// Interface for cash dispenser operations
/// </summary>
public interface ICashDispenser
{
    decimal TotalCash { get; }
    bool HasSufficientCash(decimal amount);
    bool DispenseCash(decimal amount);
    void AcceptCash(decimal amount);
    Dictionary<int, int> GetInventory();
}
