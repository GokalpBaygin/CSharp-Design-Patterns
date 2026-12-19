
using UnityEngine;

public sealed class BalanceManager
{
    private static BalanceManager instance;
    private decimal balance = 1000m;

    private BalanceManager()
    {
    }

    // Provides access to a single shared instance.
    public static BalanceManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new BalanceManager();
            }

            return instance;
        }
    }

    public decimal Balance
    {
        get
        {
            return balance;
        }
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("Amount must be greater than zero.");
        }
        else
        {
            balance += amount;
            Debug.Log(balance);
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0 || balance < amount)
        {
            Debug.LogWarning("Invalid amount or insufficient balance.");
        }
        else
        {
            balance -= amount;
            Debug.Log(balance);
        }
    }
}

public class SingletonDemo : MonoBehaviour
{
    [ContextMenu("Run Singleton Tests")]
    private void RunSingletonTests()
    {
        BalanceManager manager1 = BalanceManager.Instance;
        BalanceManager manager2 = BalanceManager.Instance;
        BalanceManager manager3 = BalanceManager.Instance;

        // Test 1: Initial balance
        Debug.Log(manager1.Balance);

        // Tests 2-3: Shared instance verification
        Debug.Log(ReferenceEquals(manager1, manager2));
        Debug.Log(ReferenceEquals(manager2, manager3));

        // Tests 4-6: Valid transactions
        manager1.Deposit(500);
        manager2.Withdraw(300);
        Debug.Log(manager3.Balance);

        // Tests 7-9: Invalid transactions
        manager1.Deposit(-100);
        manager2.Deposit(0);
        manager3.Withdraw(2000);

        // Test 10: Shared balance verification
        Debug.Log(manager1.Balance);
        Debug.Log(manager2.Balance);
        Debug.Log(manager3.Balance);
    }
}
