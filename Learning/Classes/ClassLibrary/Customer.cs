using System;
namespace ClassLibrary
{
    // Notice: Public Access Modifer
    // Also: Internal
    // This is .dll that is imported and used in Main program. So, It should be public
    // Adding reference to it
    public class Customer
    {
        // Fields
        private int _id;
        private string _name;
        // Methods
        // Constructor
        public Customer(int id, string name)
        {
            this._id = id;
            this._name = name;
        }

    }
    // AI Generated Example 
    internal class BankAccount
    {
    // ===== Fields with access modifiers =====

    public string Owner;                 // accessible everywhere
    internal int InternalId;             // same assembly only
    private double Balance;              // only inside this class
    protected string AccountType;        // derived classes
    protected internal string BankName;  // same assembly OR derived
    private protected string SecretCode; // derived + same assembly

    // ===== const (static automatically) =====
    public const string BankCountry = "Egypt";

    // ===== static =====
    public static int TotalAccounts = 0;

    // ===== readonly =====
    public readonly DateTime CreatedAt;

    // ===== Constructor =====
    public BankAccount(string owner, string type)
    {
        Owner = owner;
        AccountType = type;
        Balance = 0;
        CreatedAt = DateTime.Now;

        SecretCode = "XYZ123";
        InternalId = ++TotalAccounts;
    }

    // ===== Public Method =====
    public void Deposit(double amount)
    {
        Balance += amount;
    }

    // ===== Protected Method =====
    protected void ShowBalance()
    {
        Console.WriteLine($"Balance: {Balance}");
    }

    // ===== Private Method =====
    private void ResetBalance()
    {
        Balance = 0;
    }

    // ===== Static Method =====
    public static void ShowTotalAccounts()
    {
        Console.WriteLine($"Total Accounts: {TotalAccounts}");
    }
}
}
