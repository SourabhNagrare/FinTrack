Console.WriteLine("Welcome to FinTrack! -version 0.1");

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n--- FinTrack Menu ---");
    Console.WriteLine("1. Add Expense");
    Console.WriteLine("2. View Expenses");
    Console.WriteLine("3. Exit");
    Console.Write("Enter your choice: ");

    string input = Console.ReadLine();

    // int choice = 0; 


    try
    {
        int choice = int.Parse(input);
        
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
            Console.WriteLine("Add expense selected");
            break;

        case 2:
            Console.WriteLine("View expenses selected");
            break;

        case 3:
            Console.WriteLine("Exiting Fintrack. Goodbye!");
            isRunning = false;
            break;


        default:
            Console.WriteLine("Invalid choice! 1,2 ya 3 me se hi choose kar");
            break;
    }
}