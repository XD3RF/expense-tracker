
Tracker tracker = new Tracker();


string? userInput;
int option = -1;

tracker.Add(TransactionType.Income, Category.Salary, 1000, "test", DateTime.Now);
tracker.Add(TransactionType.Expense, Category.ClothesAndBeauty, 5423, "test2", DateTime.Now);

do
{
    Console.Clear();
    Console.WriteLine("Select an option by inputing desired number:");
    Console.WriteLine();
    Console.WriteLine("1.Add new");
    Console.WriteLine("2.Show all entries");
    Console.WriteLine("3.Delete entry");
    Console.WriteLine("4.Show balance");
    Console.WriteLine("0.Exit");
    userInput = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(userInput))
    {
        Console.WriteLine("Invalid input. Try again.");
        continue;
    }
    else
    {
        if (!int.TryParse(userInput, out option))
        {
            Console.WriteLine("Input must be a number. Try again.");
            continue;
        }
    }

    switch (option)
    {
        case 1:
            break;
        case 2:
            Console.WriteLine($"{"ID",-4} | {"Date",-8} | {"Type",-8} | {"Category",-16} | {"Amount",14} | Description");

            ShowAll(tracker);

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        case 3:
            break;
        case 4:
            ShowBalance(tracker);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        case 0:
        Console.WriteLine("Bye!");
            break;

        default:
            Console.WriteLine("Number was out of range try again.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
    }




} while (option != 0);


static void ShowAll(Tracker tracker)
{
    var entries = tracker.GetAll();

    if (!entries.Any())
    {
        Console.WriteLine("No entries yet!");
    }
    else
    {
        foreach (Transaction entry in entries)
        {
            Console.WriteLine(entry);
        }
    }

}

static void ShowBalance(Tracker tracker)
{
    if (!tracker.GetAll().Any())
    {
        Console.WriteLine("You don't have any transactions yet.");
        return;
    }

    decimal balance = tracker.Balance();
    Console.WriteLine("Your current balance equals:");
    Console.WriteLine($"{balance:C}");
}