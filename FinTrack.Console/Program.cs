using System;
using System.Linq;
using System.Text.Json;
using System.IO;

Console.WriteLine("Welcome to FinTrack! -version 0.1");

bool isRunning = true;

List<Transaction> expenses = new List<Transaction>();

LoadData(expenses);

while (isRunning)
{
    Console.WriteLine("\n--- FinTrack Menu ---");
    Console.WriteLine("1. Add Expense");
    Console.WriteLine("2. View Expenses");
    Console.WriteLine("3. Exit");
    Console.Write("Enter your choice: ");

    string input = Console.ReadLine();

    int choice = 0; 


    try
    {
        choice = int.Parse(input);
        
    }
    catch(FormatException)
    {
        Console.WriteLine("Enter the input properly!!");
        continue;
    }


    switch (choice)
    {
        case 1:
            int amount;
            while (true)
            {
                Console.WriteLine("Enter the amount: ");
                if(int.TryParse(Console.ReadLine(), out amount) && amount > 0)
                {
                    break;
                }
                Console.WriteLine("Invalid amount! Enter a positive whole number");
            }

            string category;
            while (true)
            {
                Console.WriteLine("Enter the category name: ");
                category = Console.ReadLine().Trim();

                if (!string.IsNullOrWhiteSpace(category))
                {
                    break;
                }
                Console.WriteLine("Category cannot be empty!");
            }

            //Category Agar nhi hai to bana do, agar hai to add kardo 
            Transaction newTransaction = new Transaction(amount, category);

            if (newTransaction.IsValid()) //Yahan ky use karu??
            {
                expenses.Add(newTransaction);
                Console.WriteLine("Expense added successfully!");
            }

            else
            {
                Console.WriteLine("Error: Data is invalid!");
            }
            break;

        case 2:
            if(expenses.Count == 0)
                Console.WriteLine("No expensess yet!");

            else
            {
                Console.WriteLine("\n-----------------------------");
                Console.WriteLine("Amount\t\t | Category\t | Date");
                Console.WriteLine("-----------------------------");


                foreach(var item in expenses)
                {
                    //using PadRight to maintain spacing.
                    Console.WriteLine($"{item.Amount.ToString().PadRight(15)} | {item.Category.PadRight(10)} | {item.Date.ToShortDateString()}");
                }


                Console.WriteLine("-----------------------------");
                
                int total = expenses.Sum(exp => exp.Amount);
                Console.WriteLine($"Total Expenses: {total}");

                Console.WriteLine("-----------------------------");

            }

            break;

        case 3:
            Console.WriteLine("Exiting Fintrack. Goodbye!");
            SaveData(expenses);
            isRunning = false;
            break;


        default:
            Console.WriteLine("Invalid choice! Please enter either 1,2 or 3");
            break;
    }
}

static void SaveData(List<Transaction> expenses)
{
    string jsonString = JsonSerializer.Serialize(expenses);

    File.WriteAllText("data.json", jsonString);
    Console.WriteLine("Data saved successfully!");
}

static void LoadData(List<Transaction> expenses)
{
    if (File.Exists("data.json"))
    {
        string jsonString = File.ReadAllText("data.json");

        List<Transaction> loadedExpenses = JsonSerializer.Deserialize<List<Transaction>>(jsonString);

        if(loadedExpenses != null)
        {
            expenses.AddRange(loadedExpenses);
            Console.WriteLine("Previous data loaded successfully!");
        }
    }
}