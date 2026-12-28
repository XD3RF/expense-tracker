public interface IDataStore
{
    void Save(List<Transaction> transactions);
    List<Transaction> Load();
}