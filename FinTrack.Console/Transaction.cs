using System.Runtime;

public class Transaction
{
    public int Id, Amount;
    public string Category;
    public DateTime Date = DateTime.Now; 

    public Transaction(int amount, string category)
    {
        Amount = amount;
        Category = category;
    }

    public bool IsValid()
    {
        if(Amount <= 0) return false;
        if(string.IsNullOrWhiteSpace(Category)) return false;
        return true;
    }

}