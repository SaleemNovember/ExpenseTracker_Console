using ExpenseTracker;

Console.WriteLine("Welcome to your Personal Expense Tracker!");
Console.WriteLine();
DBInitializer.Initialize();
UserSection.HomeSection();

Console.ReadKey();