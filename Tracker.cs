


public class Tracker
{
    private readonly IDataStore _store;

    private List<Transaction> _transactions;

    public Tracker(IDataStore istore)
    {
        _store = istore;
        _transactions = _store.Load();
    }





    public List<Transaction> GetAll()
    {
        return _transactions.ToList();
    }

    public void Add(TransactionType type, Category category, decimal amount, string description, DateTime date)
    {
        int id;

        if (!_transactions.Any())
            id = 1;
        else
        {
            id = _transactions.Max(x => x.Id) + 1;
        }

        Transaction transaction = new Transaction(id, type, category, amount, description, date);

        _transactions.Add(transaction);
        _store.Save(_transactions);

    }

    public bool Remove(int id)
    {
        Transaction? found = _transactions.FirstOrDefault(x => x.Id == id);

        if (found == null)
        {
            return false;

        }
        else
        {
            _transactions.Remove(found);
            _store.Save(_transactions);
            return true;
        }
    }

    public decimal Sum(TransactionType type)
    {
        var targets = _transactions.Where(t => t.Type == type);
        decimal final = targets.Sum(x => x.Amount);
        return final;
    }

    public decimal Balance()
    {
        var income = _transactions.Where(t => t.Type == TransactionType.Income);
        var expense = _transactions.Where(t => t.Type == TransactionType.Expense);
        decimal incomeAmount = income.Sum(t => t.Amount);
        decimal expenseAmount = expense.Sum(t => t.Amount);

        return incomeAmount - expenseAmount;
    }
    public Dictionary<Category, decimal> MonthlySummary(int month, int year)
    {
        var expenses = _transactions.Where(x => x.Type == TransactionType.Expense &&
        x.Date.Year == year &&
        x.Date.Month == month);
        var groups = expenses.GroupBy(x => x.Category);
        var entries = groups.ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));
        return entries;


    }











}