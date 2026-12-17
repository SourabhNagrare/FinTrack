public class Category
{
    public int Id{get; set; }
    public string Name {get; set; }
    public List<Transaction> Transactions {get; set; } = new List<Transaction>();

    public Category() { }

    public Category(string name)
    {
        Name = name;
    }
}