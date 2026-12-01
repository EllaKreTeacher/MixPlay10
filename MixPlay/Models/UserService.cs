using MySql.Data.MySqlClient;

namespace MixPlay.Models;

// The service for the Users table: all the SQL for users is here and only here.
// Registered in Program.cs with AddScoped, and pages get it with @inject.

public class UserService
{
    private readonly string _connectionString =
        "server=localhost;user id=root;password=1234;database=mixplay";

    // All the users, sorted by name (for the admin page)
    public List<User> GetUsers()
    {
        List<User> users = new List<User>();
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "SELECT * FROM Users ORDER BY UserName";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(ReadUser(reader));
        }
        return users;
    }

    // Turns the current row of the reader into a User object
    private User ReadUser(MySqlDataReader reader)
    {
        string userName = reader.GetString("UserName");
        string email = reader.GetString("Email");
        string password = reader.GetString("Password");
        bool isAdmin = Convert.ToBoolean(reader["IsAdmin"]);
        User user = new User(userName, email, password, isAdmin);
        user.SetId(Convert.ToInt32(reader["Id"]));
        return user;
    }

    // Adds a new user and saves the Id that MySQL gave it in the object
    public bool AddUser(User user)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "INSERT INTO Users (UserName, Email, Password, IsAdmin) " +
                     "VALUES (@userName, @email, @password, @isAdmin)";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userName", user.GetUserName());
        command.Parameters.AddWithValue("@email", user.GetEmail());
        command.Parameters.AddWithValue("@password", user.GetPassword());
        command.Parameters.AddWithValue("@isAdmin", user.GetIsAdmin());
        command.ExecuteNonQuery();

        string idSql = "SELECT LAST_INSERT_ID();";
        using MySqlCommand idCommand = new MySqlCommand(idSql, connection);
        user.SetId(Convert.ToInt32(idCommand.ExecuteScalar()));
        return true;
    }

    // Saves all the fields of an existing user. Returns false if there is no such Id
    public bool UpdateUser(User user)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "UPDATE Users SET UserName = @userName, Email = @email, " +
                     "Password = @password, IsAdmin = @isAdmin WHERE Id = @id";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userName", user.GetUserName());
        command.Parameters.AddWithValue("@email", user.GetEmail());
        command.Parameters.AddWithValue("@password", user.GetPassword());
        command.Parameters.AddWithValue("@isAdmin", user.GetIsAdmin());
        command.Parameters.AddWithValue("@id", user.GetId());
        int rows = command.ExecuteNonQuery();
        return rows > 0;
    }

    // Deletes a user. Their comments are deleted too (ON DELETE CASCADE)
    public bool DeleteUser(int id)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "DELETE FROM Users WHERE Id = @id";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        int rows = command.ExecuteNonQuery();
        return rows > 0;
    }

    // Returns the user with this name and password, or null. Both are parameters (no SQL injection)
    public User? Login(string userName, string password)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "SELECT * FROM Users WHERE UserName = @userName AND Password = @password";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userName", userName);
        command.Parameters.AddWithValue("@password", password);
        using MySqlDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ReadUser(reader);
        }
        else
        {
            return null;
        }
    }

    // True if the user name is already taken (checked before AddUser)
    public bool UserNameExists(string userName)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "SELECT COUNT(*) FROM Users WHERE UserName = @userName";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@userName", userName);
        int count = Convert.ToInt32(command.ExecuteScalar());
        return count > 0;
    }

    // True if the email is already registered
    public bool EmailExists(string email)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "SELECT COUNT(*) FROM Users WHERE Email = @email";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@email", email);
        int count = Convert.ToInt32(command.ExecuteScalar());
        return count > 0;
    }
}
