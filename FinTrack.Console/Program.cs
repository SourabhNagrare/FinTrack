using System;
using System.IO;
using Fintrack.Console.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

bool isTrue = true;

// 1. Configuration setup (to read appsettings.json)
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

// 2. Taking connection string
var connectionString = configuration.GetConnectionString("DefaultConnection");

// 3. Creating DBContext Options
var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
optionsBuilder.UseSqlServer(connectionString);

// 4. DbContext ka instance banao
using var dbContext = new AppDbContext(optionsBuilder.Options);

// 5. Database connection test
if (dbContext.Database.CanConnect())
{
    Console.WriteLine("Database connected successfully!");
}
else
{
    Console.WriteLine("Database connection failed!");
}

while (isTrue)
{
    System.Console.WriteLine("\n---Fintrack Menu---");
    System.Console.WriteLine("Option 1: Add Expense");
    System.Console.WriteLine("Option 2: View Expense");
    System.Console.WriteLine("Option 3: Search Expense");
    System.Console.WriteLine("Option 4: Exit.");

    int choice = 0;
    try
    {
        choice = int.Parse(Console.ReadLine());
    }
    catch (FormatException)
    {
        Console.WriteLine("Please enter a valid number.. ");
        continue;
    }

    switch (choice)
    {
        case 1:
            int amount = 0;
            try
            {
                Console.WriteLine("Enter the amount: ");
                amount = int.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid Input!! please enter a valid number.");
                break;
            }

            Console.WriteLine("Enter the Category: ");
            string category = Console.ReadLine();

            // Object Creation
            Transaction newTx = new Transaction();
            newTx.Amount = amount;
            newTx.Category = category;
            newTx.Date = DateTime.Now;

            dbContext.Transactions.Add(newTx);
            dbContext.SaveChanges(); // This saves into the database

            System.Console.WriteLine("Expenses added successfully to Database!");
            break;

        case 2:
            // Fetch from database instead of list
            var dbExpenses = dbContext.Transactions.ToList();
            ViewExpenses(dbExpenses);
            break;

        case 3:
            Console.WriteLine("Enter the keyword you wanna search: ");
            string keyword = Console.ReadLine();
            
            // Fetch matching records from database
            var searchResults = dbContext.Transactions
                .Where(e => e.Category.ToLower().Contains(keyword.ToLower()))
                .ToList();

            if(searchResults.Count > 0) 
            {
                foreach(Transaction i in searchResults)
                {
                    Console.WriteLine($"Amount: {i.Amount} | Category : {i.Category} | Date : {i.Date.ToShortDateString()}");
                }
            }
            else
            {
                Console.WriteLine("No matching record found.");
            }

            Console.ReadLine();
            break;

        case 4:
            System.Console.WriteLine("Exiting app, GoodBye!");
            isTrue = false;
            break;

        default:
            System.Console.WriteLine("Enter a valid option number!!");
            break;
    }
}

static void ViewExpenses(List<Transaction> expenses)
{
    if (expenses.Count == 0)
    {
        Console.WriteLine("No expenses added yet!");
        return; 
    }
    
    foreach (Transaction i in expenses)
    {
        Console.WriteLine($"Amount: {i.Amount} | Category : {i.Category} | Date : {i.Date.ToShortDateString()}");
    }

    int totalExpenses = expenses.Sum(item => item.Amount);
    var categoryTotals = expenses.GroupBy(item => item.Category).ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

    Console.WriteLine("---------------------");
    Console.WriteLine($"Total Expenses: {totalExpenses}");

    foreach(var pair in categoryTotals)
    {
        Console.WriteLine($"{pair.Key}: {pair.Value}");
    }
    Console.ReadLine();
}

public class Transaction
{
    public int Id { get; set; }
    public int Amount { get; set; }
    public string Category { get; set; }
    public DateTime Date { get; set; }
}