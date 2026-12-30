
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

        Assert.Equal(1,fakeDataStore.SavedCount);
        Assert.Single(fakeDataStore.Stored);

    }



}