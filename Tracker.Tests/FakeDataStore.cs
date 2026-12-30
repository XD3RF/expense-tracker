
public class FakeDataStore : IDataStore
{
    public List<Transaction> Stored = new List<Transaction>();
    public int SavedCount = 0;

    public List<Transaction> Load()
    {
        return Stored.ToList();
    }
    public void Save(List<Transaction> transactions)
    {
        Stored = transactions.ToList();
        SavedCount++;
    }
}