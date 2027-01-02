
public class TrackerTests
{
    [Fact]
    public void Balance_ReturnsIncomeMinusExpenses()
    {
        // Arrange
        FakeDataStore fakeDataStore = new FakeDataStore();
        Tracker tracker = new Tracker(fakeDataStore);
        tracker.Add(TransactionType.Income, Category.Salary, 1000, "salary", DateTime.Now);
        tracker.Add(TransactionType.Expense, Category.Groceries, 300, "food", DateTime.Now);
        // Act

        decimal balance = tracker.Balance();

        // Assert

        Assert.Equal(700m, balance);

    }
    [Fact]
    public void Remove_NonExistingId_ReturnsFalse()
    {
        // Arrange
        FakeDataStore fakeDataStore = new FakeDataStore();
        Tracker tracker = new Tracker(fakeDataStore);
        tracker.Add(TransactionType.Income, Category.Salary, 1000, "salary", DateTime.Now);
        // Act

        bool removed = tracker.Remove(99);
        int count = tracker.GetAll().Count();


        // Assert

        Assert.False(removed);
        Assert.Equal(1, count);

    }

    [Fact]
    public void Remove_ExistingId_ReturnsTrue()
    {
        // Arrange
        FakeDataStore fakeDataStore = new FakeDataStore();
        Tracker tracker = new Tracker(fakeDataStore);
        tracker.Add(TransactionType.Income, Category.Salary, 1000, "salary", DateTime.Now);

        // Act

        bool removed = tracker.Remove(1);
        int count = tracker.GetAll().Count();


        // Assert

        Assert.True(removed);
        Assert.Equal(0, count);

    }

    [Fact]

    public void Add_SavesData()
    {
        //Arrange
        FakeDataStore fakeDataStore = new FakeDataStore();
        Tracker tracker = new Tracker(fakeDataStore);

        // Act
        tracker.Add(TransactionType.Expense, Category.ClothesAndBeauty, 500, "dress", DateTime.Now);

        // Assert

        Assert.Equal(1, fakeDataStore.SavedCount);
        Assert.Single(fakeDataStore.Stored);

    }

    [Fact]

    public void Add_NonPositiveAmount_Throws()
    {
        //Arrange
        FakeDataStore fakeDataStore = new FakeDataStore();
        Tracker tracker = new Tracker(fakeDataStore);

        //Act 
        Assert.Throws<ArgumentOutOfRangeException>(() => tracker.Add(TransactionType.Expense, Category.ClothesAndBeauty, -500, "dress", DateTime.Now));

        //Assert
        Assert.Equal(0, fakeDataStore.SavedCount);
    }

    [Fact]

    public void MonthlySummary_GroupsExpensesByCategory_ForGivenMonth()
    {
        //Arrange
        FakeDataStore fakeDataStore = new FakeDataStore();
        Tracker tracker = new Tracker(fakeDataStore);
        tracker.Add(TransactionType.Expense, Category.Groceries, 500m, "Groceries", new DateTime(2026, 5, 10));
        tracker.Add(TransactionType.Expense, Category.Groceries, 300m, "Groceries", new DateTime(2026, 5, 10));
        tracker.Add(TransactionType.Expense, Category.Bills, 700m, "Bills", new DateTime(2026, 5, 10));
        tracker.Add(TransactionType.Income, Category.Salary, 4000m, "Salary", new DateTime(2026, 5, 9));
        tracker.Add(TransactionType.Expense, Category.ClothesAndBeauty, 200m, "Dress", new DateTime(2026, 6, 10));

        //Act
        Dictionary<Category, decimal> result = tracker.MonthlySummary(5, 2026);


        //Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(800m, result[Category.Groceries]);
        Assert.Equal(700m, result[Category.Bills]);

    }

    [Fact]

    public void Add_IDAddedCorrectly()
    {
        //Arrange
        FakeDataStore fakeDataStore = new FakeDataStore();
        Tracker tracker = new Tracker(fakeDataStore);
        //Act

        tracker.Add(TransactionType.Expense, Category.Groceries, 500m, "Groceries", new DateTime(2026, 5, 10));
        tracker.Add(TransactionType.Expense, Category.Groceries, 300m, "Groceries", new DateTime(2026, 5, 10));
        tracker.Add(TransactionType.Expense, Category.ClothesAndBeauty, 200m, "Dress", new DateTime(2026, 6, 10));
        tracker.Remove(2);
        tracker.Add(TransactionType.Expense, Category.Subscriptions, 20m, "Netflix", new DateTime(2026, 6, 10));
        List<Transaction> data = tracker.GetAll();

        //Assert
        Assert.Equal(1,data[0].Id);
        Assert.Equal(3,data[1].Id);
        Assert.Equal(4,data[2].Id);
    }

    [Fact]

    public void Constructor_LoadsExistingTransactions_WithoutSaving()
    {
        //Arrange
        FakeDataStore fakeDataStore = new FakeDataStore();
        fakeDataStore.Stored.Add(new Transaction(1,TransactionType.Expense, Category.Subscriptions, 20m, "Netflix", new DateTime(2026, 6, 10)));
        fakeDataStore.Stored.Add(new Transaction(2,TransactionType.Expense, Category.Subscriptions, 30m, "Disney", new DateTime(2026, 6, 10)));
        
        //Act

        Tracker tracker = new Tracker(fakeDataStore);
        List<Transaction> data = tracker.GetAll();
        decimal balance = tracker.Balance();
        
        //Assert

        Assert.Equal(2,data.Count);
        Assert.Equal(-50m,balance);
        Assert.Equal(0,fakeDataStore.SavedCount);
    }




}