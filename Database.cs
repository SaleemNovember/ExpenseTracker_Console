using System;
using MySqlConnector;

namespace ExpenseTracker;

public class Database
{
    private static string _dbConnectionString = "Server=localhost;Database=expense_tracker;User ID=root;Password=YOUR_PASSWORD;";

    public static MySqlConnection GetConnection()
    {
        return new MySqlConnection(_dbConnectionString);
    }
}
