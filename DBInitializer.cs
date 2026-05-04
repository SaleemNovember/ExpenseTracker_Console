using System;
using MySqlConnector;

namespace ExpenseTracker;

public class DBInitializer
{
    public static async Task Initialize()
    {
        await CreateTables();
    }

    private static async Task CreateTables()
    {
        using var conn = Database.GetConnection();
        await conn.OpenAsync();
        using var transaction = await conn.BeginTransactionAsync();
        try
        {
            string sql = @"
            CREATE TABLE IF NOT EXISTS Users (
            user_id INT AUTO_INCREMENT PRIMARY KEY,
            username VARCHAR(50) NOT NULL UNIQUE,
            password VARCHAR(255) NOT NULL,
            created_at DATETIME DEFAULT CURRENT_TIMESTAMP
            );";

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
            using var cmd = new MySqlCommand(sql, conn, transaction);
            using var cmd0 = new MySqlCommand(sql0, conn, transaction);
            await cmd.ExecuteNonQueryAsync();
            await cmd0.ExecuteNonQueryAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}
