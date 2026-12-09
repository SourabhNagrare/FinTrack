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

            Console.WriteLine($"Amount: {amount} and the Category is {category}");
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