
Transaction t1 = new Transaction(1,TransactionType.Income,Category.Salary,1000,"xxxx",new DateTime(26,12,15));
Transaction t2 = new Transaction(2,TransactionType.Expense,Category.ClothesAndBeauty,500,"xxxx",new DateTime(26,12,15));
Transaction t3 = new Transaction(3,TransactionType.Expense,Category.Groceries,300,"xxxxxxxxxxxxxxxxxxxxxxxxxx",new DateTime(26,12,15));
Console.WriteLine(t1);
Console.WriteLine(t2);
Console.WriteLine(t3);