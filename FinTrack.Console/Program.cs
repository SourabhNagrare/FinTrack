Console.WriteLine("Welcome to FinTrack! -version 0.1");

bool isRunning = true;

List<string> expenses = new List<string>();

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
        //aur catch block me message print karna. ye karne bola tu lekin samjha nhi matlab ky karna hai mujhe
    }


    switch (choice)
    {
        case 1:
            Console.WriteLine("Enter the amount: ");
            string amount = Console.ReadLine(); // pehle i did this then saw your note, to i changed to string, {int amount = int.Parse(Console.ReadLine());}


            Console.WriteLine("Enter the category: ");
            string category = Console.ReadLine();

            //using String interpolation to add the data in list
            expenses.Add($"{category}: {amount}");

            Console.WriteLine("Expense added successfully!");
            break;

        case 2:
            if(expenses.Count == 0)
                Console.WriteLine("No expensess yet!");

            else
            {
                Console.WriteLine("\n--- Your Expenses ---");
                foreach(string exp in expenses)
                {
                    Console.WriteLine(exp);
                }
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