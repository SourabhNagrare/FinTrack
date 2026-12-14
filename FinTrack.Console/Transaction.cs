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

}