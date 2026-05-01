using System;
using MySqlConnector;
using ExpenseTracker;

namespace ExpenseTracker;

public class UserSection
{
    public static void HomeSection()
    {
        while (true)
        {
            Console.WriteLine("type:login == to login to one of your exiting account");
            Console.WriteLine("type:create == to create new account");
            Console.WriteLine();
            Console.Write("Enter Command:");
            string userCommand = Console.ReadLine() ?? "";
            if (userCommand == "login")
            {
                int userId = LoginSection();
                Console.Write($"Debug; userId = {userId}");
                if (userId != -1)
                {
                    TransactionSection.Dashboard(userId);
                    break;
                }
            }
            else if (userCommand == "create")
            {
                CreateUserSection();
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Error! please enter correct command");
                Console.WriteLine();
            }
        }

    }

    public static int LoginSection()
    {
        Console.WriteLine();
        Console.Write("Please Enter your username:");
        string username = Console.ReadLine() ?? "";
        Console.Write("Please Enter your password:");
        string password = Console.ReadLine() ?? "";
        Console.WriteLine();

        using var conn = Database.GetConnection();
        conn.Open();
        string sql = @"SELECT Users.user_id FROM Users WHERE username = @username AND password = @password;";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@username", username);
        cmd.Parameters.AddWithValue("@password", password);
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            int userId = reader.GetInt32("user_id");
            Console.WriteLine();
            Console.WriteLine("Welcome " + username);
            Console.WriteLine("Your user ID is : " + userId);
            return userId;
        }
        else
        {
            Console.WriteLine("Error! invalid username or password please try again");
            Console.WriteLine();
            return -1;
        }
    }

    private static bool CreateUserSection()
    {
        Console.WriteLine();
        Console.Write("Create new username:");
        string createUser = Console.ReadLine() ?? "";
        Console.Write("Create new password:");
        string createPassword = Console.ReadLine() ?? "";
        Console.WriteLine();

        try
        {
            using var conn = Database.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Users(username, password) VALUES(@createUser, @createPassword);";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@createUser", createUser);
            cmd.Parameters.AddWithValue("@createPassword", createPassword);
            cmd.ExecuteNonQuery();

            Console.WriteLine("Create user successful");
            return true;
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
}
