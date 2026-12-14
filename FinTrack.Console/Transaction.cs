using System.Runtime;

public class Transaction
{
    public int Id {get; set; }
    public int Amount {get; set; }
    public string Category {get; set; }
    public DateTime Date {get; set; } 

    public Transaction(int amount, string category)
    {
        Amount = amount;
        Category = category;
        Date = DateTime.Now;
    }
    
    //Parameterized constructor is important is for EF core
    public Transaction()
    {
        
    }

    public bool IsValid()
    {
        if(Amount <= 0) return false;
        if(string.IsNullOrWhiteSpace(Category)) return false;
        return true;
    }

}