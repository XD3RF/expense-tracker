using System.Text.Json;
using System.Text.Json.Serialization;

public class DataStore : IDataStore
{

    private string filePath = "transactions.json";
    
    private readonly JsonSerializerOptions _options = new JsonSerializerOptions {WriteIndented = true, Converters = {new JsonStringEnumConverter()}};
    public void Save(List<Transaction> transactions)
    {
        
        string file = JsonSerializer.Serialize(transactions,_options);
        File.WriteAllText(filePath,file);
    }

    public List<Transaction> Load()
    {
        if(!File.Exists(filePath))
        {
            return new List<Transaction>();
        }
        string file = File.ReadAllText(filePath);
        List<Transaction>? transactions = JsonSerializer.Deserialize<List<Transaction>>(file,_options);
        return transactions ?? new List<Transaction>();
    }



}