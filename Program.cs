using ExpenseTracker;

Console.WriteLine("Welcome to your Personal Expense Tracker v0.2.0");
Console.WriteLine();
await DBInitializer.Initialize();
await UserSection.HomeSection();

Console.ReadKey();