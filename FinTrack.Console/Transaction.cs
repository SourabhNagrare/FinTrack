public class Transaction
{
    public int Id { get; set; }
    public int Amount { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public DateTime Date { get; set; }

    public Transaction() { }

    public Transaction(int amount, Category category)
    {
        Amount = amount;
        Category = category;
        Date = DateTime.Now;
    }

    public bool IsValid()
    {
        if (Amount <= 0) return false;
        if (Category == null) return false;
        return true;
    }
}