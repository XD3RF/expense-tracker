public class Transaction
{

    public int Id { get; private set; }
    public TransactionType Type { get; private set; }
    public Category Category { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; }
    public DateTime Date { get; private set; }

    public Transaction(int id,TransactionType type, Category category, decimal amount,string description, DateTime date)
    {
        Id = id;
        Type = type;
        Category = category;
        Amount = amount;
        Description = description;
        Date = date;
    }

    public override string ToString()
    {
        switch (Type)
        {
            case TransactionType.Income:
            return $"[{Id}] {Date:dd.MM.yy} | {Type,-8} | {Category,-16} | Amount: +{Amount,-15:C} Description: {Description}";


            case TransactionType.Expense:
            return  $"[{Id}] {Date:dd.MM.yy} | {Type,-8} | {Category,-16} | Amount: -{Amount,-15:C} Description: {Description}";

            default:
            return "";
        }

    }



}