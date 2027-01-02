public class Transaction
{

    public int Id { get; private set; }
    public TransactionType Type { get; private set; }
    public Category Category { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; }
    public DateTime Date { get; private set; }

    public Transaction(int id, TransactionType type, Category category, decimal amount, string description, DateTime date)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount),"Amount cannot be less or equal to 0.");
        }

        Id = id;
        Type = type;
        Category = category;
        Amount = amount;
        Description = description;
        Date = date;
    }

    public override string ToString()
    {
        string sign = "";
        switch (Type)
        {
            case TransactionType.Income:
                sign = "+";
                break;


            case TransactionType.Expense:
                sign = "-";
                break;

            default:
                return "";
        }

        string amountText = $"{sign}{Amount:C}";

        return $"{"[" + Id + "]",-4} {Date,-8:dd.MM.yy} | {Type.ToString(),-8} | {Category.ToString(),-16} | {amountText,14} | {Description}";

    }



}