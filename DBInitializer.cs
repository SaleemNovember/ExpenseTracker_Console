using System;
using MySqlConnector;

namespace ExpenseTracker;

public class DBInitializer
{
    public static void Initialize()
    {
        CreateTables();
    }

    private static void CreateTables()
    {
        using var conn = Database.GetConnection();
        conn.Open();
        string sql = @"
            CREATE TABLE IF NOT EXISTS Users (
            user_id INT AUTO_INCREMENT PRIMARY KEY,
            username VARCHAR(50) NOT NULL UNIQUE,
            password VARCHAR(100) NOT NULL,
            created_at DATETIME DEFAULT CURRENT_TIMESTAMP
            );";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.ExecuteNonQuery();

        using var conn0 = Database.GetConnection();
        conn0.Open();
        string sql0 = @"
            CREATE TABLE IF NOT EXISTS Transactions(
            transaction_id INT AUTO_INCREMENT PRIMARY KEY,
            user_id INT NOT NULL,
            FOREIGN KEY (user_id) REFERENCES Users(user_id),
            type ENUM('income', 'expense'),
            amount INT,
            note VARCHAR(40),
            created_at DATETIME DEFAULT CURRENT_TIMESTAMP
            );";
        using var cmd0 = new MySqlCommand(sql0, conn0);
        cmd0.ExecuteNonQuery();
    }
}
