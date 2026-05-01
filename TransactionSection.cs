using MySqlConnector;

namespace ExpenseTracker;

public class TransactionSection
{

    public static void Dashboard(int userId)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Command Menu");
            Console.WriteLine("/show == Show last 30 transactions");
            Console.WriteLine("/add == Add new transaction");
            Console.WriteLine("/delete == Delete specific transaction");
            Console.WriteLine("/logout == return back to Log in section");
            Console.WriteLine();
            Console.Write("Enter Command:");
            string userCommand = Console.ReadLine() ?? "";
            Console.WriteLine();

            if (userCommand == "show")
            {
                ShowTransactions(userId);
            }
            else if (userCommand == "add")
            {
                AddNewTransaction(userId);
            }
            else if (userCommand == "delete")
            {
                DeleteTransaction(userId);
            }
            else if (userCommand == "logout")
            {
                UserSection.HomeSection();
                break;
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Error! please enter correct command");
                Console.WriteLine();
            }
        }
    }

    public static void ShowTransactions(int userId)
    {
        try
        {
            using var conn = Database.GetConnection();
            conn.Open();
            string sql = @"SELECT * FROM Transactions
            WHERE user_id = @user_id ORDER BY created_at LIMIT 30;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user_id", userId);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int transactionId = reader.GetInt32("transaction_id");
                string type = reader.GetString("type");
                int amount = reader.GetInt32("amount");
                string note = reader.GetString("note");
                DateTime createAt = reader.GetDateTime("created_at");

                Console.WriteLine($"| {transactionId} | {type} | {amount} | {note} | {createAt}|"); 
            }
        }
        catch(MySqlException ex)
        {
            Console.WriteLine(ex);
            Console.WriteLine("Please try again");
        }
    }
    public static void AddNewTransaction(int userId)
    {
        try
        {
            Console.Write("Select type (income/expense) :");
            string type = Console.ReadLine() ?? "";
            Console.Write("amount = ");
            int amount = int.Parse(Console.ReadLine() ?? "");
            Console.Write("Note :");
            string note = Console.ReadLine() ?? "";

            using var conn = Database.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Transactions(user_id, type, amount, note)
            VALUES(@user_id, @type, @amount, @note);";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user_id", userId);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@amount", amount);
            cmd.Parameters.AddWithValue("@note", note);
            cmd.ExecuteNonQuery();

            Console.WriteLine("Added new transactoin!");
        }
        catch (MySqlException ex)
        {
            Console.WriteLine(ex);
            Console.WriteLine("Please try again");
        }
    }

    public static void DeleteTransaction(int userId)
    {
        try
        {
            Console.Write("Enter transaction ID you wish to delete :");
            int transactionID = int.Parse(Console.ReadLine() ?? "");

            using var conn = Database.GetConnection();
            conn.Open();
            string sql = @"DELETE FROM Transactions WHERE user_id = @user_id AND transaction_id = @transaction_id;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user_id", userId);
            cmd.Parameters.AddWithValue("@transaction_id", transactionID);
            cmd.ExecuteNonQuery();

            Console.WriteLine("Deleted transaction ID " + transactionID);
        }
        catch(MySqlException ex)
        {
            Console.WriteLine(ex);
            Console.WriteLine("Please try again");
        }
    }
}
