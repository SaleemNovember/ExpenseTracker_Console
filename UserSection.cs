using System;
using MySqlConnector;
using ExpenseTracker;

namespace ExpenseTracker;

public class UserSection
{
    public static async Task HomeSection()
    {
        while (true)
        {
            Console.WriteLine("");
            Console.WriteLine("type:login == to login to one of your exiting account");
            Console.WriteLine("type:create == to create new account");
            Console.WriteLine("type:delete == to delete exiting user (require username/password confirmation)");
            Console.WriteLine();
            Console.Write("Enter Command:");
            string userCommand = Console.ReadLine() ?? "";
            if (userCommand == "login")
            {
                int userId = await LoginSection();
                if (userId != -1)
                {
                    await TransactionSection.Dashboard(userId);
                    break;
                }
            }
            else if (userCommand == "create")
            {
                await CreateUserSection();
            }
            else if (userCommand == "delete")
            {
                await DeleteUserSection();
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Error! please enter correct command");
                Console.WriteLine();
            }
        }
    }

    public static async Task<int> LoginSection()
    {
        Console.WriteLine();
        Console.Write("Please Enter your username:");
        string username = Console.ReadLine() ?? "";
        Console.Write("Please Enter your password:");
        string password = ReadPassword();
        Console.WriteLine();

        using var conn = Database.GetConnection();
        await conn.OpenAsync();
        string sql = @"SELECT Users.user_id, password FROM Users WHERE username = @username;";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@username", username);
        using var reader = await cmd.ExecuteReaderAsync();

        if (reader.Read())
        {
            string storedHash = reader.GetString("password");
            if (BCrypt.Net.BCrypt.Verify(password, storedHash))
            {
                int userId = reader.GetInt32("user_id");
                Console.WriteLine();
                Console.WriteLine("Welcome " + username);
                Console.WriteLine("Your user ID is : " + userId);
                return userId;
            }
            else
            {
                Console.WriteLine("Error! Invalid password");
                Console.WriteLine();
                return -1;
            }
        }
        else
        {
            Console.WriteLine("Error! username not found");
            Console.WriteLine();
            return -1;
        }
    }

    private static async Task<bool> CreateUserSection()
    {
        Console.WriteLine();
        Console.Write("Create new username:");
        string createUser = Console.ReadLine() ?? "";
        Console.Write("Create new password:");
        string createPassword = ReadPassword();
        Console.WriteLine();

        try
        {
            using var conn = Database.GetConnection();
            await conn.OpenAsync();
            using var transaction = await conn.BeginTransactionAsync();
            try
            {
                string sql = @"INSERT INTO Users(username, password) VALUES(@createUser, @createPassword);";
                using var cmd = new MySqlCommand(sql, conn, transaction);
                cmd.Parameters.AddWithValue("@createUser", createUser);
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(createPassword);
                cmd.Parameters.AddWithValue("@createPassword", hashedPassword);
                await cmd.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                Console.WriteLine("Create user successful");
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (MySqlException ex)
        {
            if (ex.Number == 1062)
            {
                Console.WriteLine("Error! username already exists");
                Console.WriteLine();
            }
            return false;
        }
    }

    public static async Task DeleteUserSection()
    {
        Console.WriteLine();
        Console.Write("Delete username:");
        string deleteUser = Console.ReadLine() ?? "";
        Console.Write("Please enter your password:");
        string password = ReadPassword();
        Console.WriteLine();

        try
        {
            string storedHash = "";
            int userId = -1;

            using (var conn = Database.GetConnection())
            {
                await conn.OpenAsync();
                string sql = @"SELECT Users.user_id, password FROM Users WHERE username = @username;";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@username", deleteUser);
                using var reader = await cmd.ExecuteReaderAsync();

                if (reader.Read())
                {
                    storedHash = reader.GetString("password");
                    userId = reader.GetInt32("user_id");
                }
            }
            if (userId <= 0)
            {
                Console.WriteLine("Error username not found");
                return;
            }
            if (!BCrypt.Net.BCrypt.Verify(password, storedHash))
            {
                Console.WriteLine("Error password Invalid");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"You selected User {deleteUser} User id = {userId} for delete");
            Console.Write("Confirm Delete ? (Y/N):");
            string userCommand = Console.ReadLine() ?? "";
            if (userCommand == "Y")
            {
                using var conn2 = Database.GetConnection();
                await conn2.OpenAsync();
                using var transaction = await conn2.BeginTransactionAsync();
                try
                {
                    string sql0 = @"DELETE FROM Transactions WHERE user_id = @user_id;";
                    using var cmd1 = new MySqlCommand(sql0, conn2, transaction);
                    string sql1 = @"DELETE FROM Users WHERE user_id = @user_id;";
                    using var cmd2 = new MySqlCommand(sql1, conn2, transaction);
                    cmd1.Parameters.AddWithValue("@user_id", userId);
                    cmd2.Parameters.AddWithValue("@user_id", userId);
                    await cmd1.ExecuteNonQueryAsync();
                    await cmd2.ExecuteNonQueryAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }

                Console.WriteLine();
                Console.WriteLine($"Deleted user: {deleteUser}");
                Console.WriteLine();
            }
            else if (userCommand == "N")
            {
                return;
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Error! please enter correct command");
                Console.WriteLine();
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            Console.WriteLine("Please try again");
        }
    }

    public static string ReadPassword()
    {
        string password = "";
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
                break;
            else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password = password[..^1];
                Console.Write("\b \b");
            }
            else
            {
                password += key.KeyChar;
                Console.Write("*");
            }

        }
        Console.WriteLine();
        return password;
    }
}
