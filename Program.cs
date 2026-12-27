

DataStore dataStore = new DataStore();
Tracker tracker = new Tracker(dataStore.Load());

string? userInput;
int option = -1;


do
{
    Console.Clear();
    Console.WriteLine("Select an option by inputing desired number:");
    Console.WriteLine();
    Console.WriteLine("1.Add new");
    Console.WriteLine("2.Show all entries");
    Console.WriteLine("3.Delete entry");
    Console.WriteLine("4.Show balance");
    Console.WriteLine("5.Monthly summary");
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
            AddEntry(tracker);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        case 2:
            PrintHeader();
            ShowAll(tracker);

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        case 3:
            DeleteEntry(tracker);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        case 4:
            ShowBalance(tracker);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        case 5:
            ShowMonthlySummary(tracker);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
        case 0:
            Console.WriteLine("Bye!");
            dataStore.Save(tracker.GetAll());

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

static void DeleteEntry(Tracker tracker)

{
    string? input;

    List<Transaction> entries = tracker.GetAll();

    if (!entries.Any())
    {
        Console.WriteLine("No entries yet!.");
        return;
    }
    PrintHeader();
    ShowAll(tracker);

    Console.WriteLine("Enter ID to delete: ");
    input = Console.ReadLine();

    if (!int.TryParse(input, out int id))
    {
        Console.WriteLine("Input wasn't a number, please enter a number.");
        return;
    }

    if (tracker.Remove(id))
    {
        Console.WriteLine("Deleted!");
    }
    else
    {
        Console.WriteLine("ID not found");
    }




}


static void AddEntry(Tracker tracker)
{
    string description;
    decimal amount;
    bool valid = false;
    TransactionType type;
    Category category;
    DateTime date = DateTime.Now;


    ShowStep("Type");
    TransactionType[] types = Enum.GetValues<TransactionType>();

    DisplayOptions(types);
    Console.WriteLine();
    Console.WriteLine("Enter a type(or '0' to exit): ");

    int typeChoice = ReadChoice(types.Length);
    if (typeChoice == 0) return;
    type = types[typeChoice - 1];


    ShowStep("Category");
    Category[] categories = Enum.GetValues<Category>();
    DisplayOptions(categories);


    Console.WriteLine();
    Console.WriteLine("Enter category(or '0' to exit): ");

    int categoryChoice = ReadChoice(categories.Length);
    if (categoryChoice == 0) return;
    category = categories[categoryChoice - 1];

    ShowStep("Amount");
    Console.WriteLine("Enter amount(or '0' to exit): ");

    decimal chosenAmount = ReadAmount();
    if (chosenAmount == 0) return;
    amount = chosenAmount;

    ShowStep("Description");
    Console.WriteLine("Enter description(or '0' to exit): ");
    description = ReadString();
    if (description == "0") return;

    do
    {
        Console.Clear();
        Console.WriteLine("Confirm your choices: ");
        Console.WriteLine($"Type: {type}");
        Console.WriteLine($"Category: {category}");
        Console.WriteLine($"Amount: {amount:C} ");
        Console.WriteLine($"Description: {description}\n ");
        Console.WriteLine("Do you want to correct any thing? (y/n)");
        bool wantsChange = ReadYesNo();
        if (!wantsChange)
        {
            valid = true;
        }
        else
        {
            Console.WriteLine("Which value do you want to change(or '0' to exit): ");
            Console.WriteLine("1.Type");
            Console.WriteLine("2.Category ");
            Console.WriteLine("3.Amount ");
            Console.WriteLine("4.Description");
            int changeNumber = ReadChoice(4);
            switch (changeNumber)
            {
                case 0:
                    break;
                case 1:
                    ShowStep("Type");
                    DisplayOptions(types);
                    Console.WriteLine("Enter a type: ");
                    Console.WriteLine();
                    int testType = ReadChoice(types.Length);
                    if (testType == 0) break;
                    type = types[testType - 1];
                    break;
                case 2:
                    ShowStep("Category");
                    DisplayOptions(categories);
                    Console.WriteLine();
                    Console.WriteLine("Enter category: ");
                    int testCategory = ReadChoice(categories.Length);
                    if (testCategory == 0) break;
                    category = categories[testCategory - 1];
                    break;
                case 3:
                    ShowStep("Amount");
                    Console.WriteLine();
                    Console.WriteLine("Enter amount: ");
                    decimal testAmount = ReadAmount();
                    if (testAmount == 0) break;
                    amount = testAmount;
                    break;
                case 4:
                    ShowStep("Description");
                    Console.WriteLine();
                    Console.WriteLine("Enter description: ");
                    string testDescription = ReadString();
                    if (testDescription == "0") break;
                    description = testDescription;
                    break;
                default:
                    break;
            }
        }


    } while (!valid);

    try
    {
        tracker.Add(type, category, amount, description, date);
        Console.WriteLine("You add a new entry!");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine(ex.Message);
    }

}



static void PrintHeader()
{
    Console.WriteLine($"{"[ID]",-4} | {"Date",-8} | {"Type",-8} | {"Category",-16} | {"Amount",14} | Description");
}

static int ReadChoice(int max)
{
    int choice;
    bool valid = false;
    do
    {
        string? input = Console.ReadLine();
        valid = int.TryParse(input, out choice) && choice <= max && choice >= 0;

        if (!valid)
        {
            Console.WriteLine("Invalid choice, try again. ");
        }

    } while (!valid);

    return choice;
}

static decimal ReadAmount()
{
    decimal amount;
    string? input;
    bool valid;
    do
    {
        input = Console.ReadLine();
        valid = decimal.TryParse(input, out amount) && amount >= 0;
        if (!valid)
        {
            Console.WriteLine("Invalid amount. Try again. ");
        }


    } while (!valid);

    return amount;
}

static string ReadString()
{
    string? input;
    bool valid;
    do
    {
        input = Console.ReadLine();
        valid = !string.IsNullOrWhiteSpace(input);
        if (!valid)
        {
            Console.WriteLine("Inputed description was invalid. Try again. ");
        }


    } while (!valid);

    return input!;

}

static void DisplayOptions<T>(T[] array)
{
    for (int i = 0; i < array.Length; i++)
    {
        Console.WriteLine($"{i + 1}. {array[i]}");
    }
}

static bool ReadYesNo()
{
    bool valid = false;
    string? input;
    do
    {
        input = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(input))
        {
            input = input.ToLower().Trim();
            if (input == "y" || input == "n")
            {
                valid = true;
            }
            else
            {
                Console.WriteLine("Type y or n");
            }
        }
        else
        {
            Console.WriteLine("Type y or n");
        }



    } while (!valid);

    if (input == "y")
    {
        return true;
    }
    else
    {
        return false;
    }
}

static int ReadYear()
{
    string? input;
    bool isValid = false;
    int year;
    do
    {
        input = Console.ReadLine();

        isValid = int.TryParse(input, out year) && year >= 2000;
        if (!isValid)
            Console.WriteLine("Invalid input. Try again.");


    } while (!isValid);

    return year;
}

static void ShowStep(string title)
{

    Console.Clear();
    Console.WriteLine($"=== Add entry: {title} ===");

}

static void ShowMonthlySummary(Tracker tracker)
{
    Console.WriteLine("Enter a month (1-12. or '0' to exit): ");
    int month = ReadChoice(12);
    if (month == 0)
        return;

    Console.WriteLine("Enter a year: ");
    int year = ReadYear();
    Dictionary<Category, decimal> summary = tracker.MonthlySummary(month, year);
    if (!summary.Any())
    {
        Console.WriteLine("No expenses in this period");
        return;
    }
    var orderedSummary = summary.OrderByDescending(p => p.Value);

    foreach (var pair in orderedSummary)
    {
        Console.WriteLine($"{pair.Key,-16} {pair.Value,12:C}");
    }
    decimal sum = summary.Values.Sum();
    Console.WriteLine($"\nTotal expenses value: {sum:C}");

}