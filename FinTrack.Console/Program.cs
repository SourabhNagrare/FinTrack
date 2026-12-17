using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Welcome to FinTrack! -version 0.1");

bool isRunning = true;

using var db = new AppDbContext();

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
    catch (FormatException)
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
                if (int.TryParse(Console.ReadLine(), out amount) && amount > 0)
                {
                    break;
                }
                Console.WriteLine("Invalid amount! Enter a positive whole number");
            }

            string categoryName;
            while (true)
            {
                Console.WriteLine("Enter the category name: ");
                categoryName = Console.ReadLine().Trim();

                if (!string.IsNullOrWhiteSpace(categoryName))
                {
                    break;
                }
                Console.WriteLine("Category cannot be empty!");
            }

            // Category pehle se DB me hai ya nahi check karo
            var existingCategory = db.Categories.FirstOrDefault(c => c.Name == categoryName);

            if (existingCategory == null)
            {
                // Nayi category banao aur save karo
                existingCategory = new Category(categoryName);
                db.Categories.Add(existingCategory);
                db.SaveChanges();
            }

            // Ab naya transaction banao aur save karo
            Transaction newTransaction = new Transaction(amount, existingCategory);

            if (newTransaction.IsValid())
            {
                db.Transactions.Add(newTransaction);
                db.SaveChanges();
                Console.WriteLine("Expense added successfully!");
            }
            else
            {
                Console.WriteLine("Error: Data is invalid!");
            }
            break;

        case 2:
            var expenses = db.Transactions.Include(t => t.Category).ToList();

            if (expenses.Count == 0)
                Console.WriteLine("No expenses yet!");

            else
            {
                Console.WriteLine("\n-----------------------------");
                Console.WriteLine("Amount\t\t | Category\t | Date");
                Console.WriteLine("-----------------------------");

                foreach (var item in expenses)
                {
                    Console.WriteLine($"{item.Amount.ToString().PadRight(15)} | {item.Category.Name.PadRight(10)} | {item.Date.ToShortDateString()}");
                }

                Console.WriteLine("-----------------------------");

                int total = expenses.Sum(exp => exp.Amount);
                Console.WriteLine($"Total Expenses: {total}");

                Console.WriteLine("-----------------------------");
            }

            break;

        case 3:
            Console.WriteLine("Exiting Fintrack. Goodbye!");
            isRunning = false;
            break;

        default:
            Console.WriteLine("Invalid choice! Please enter either 1,2 or 3");
            break;
    }
}