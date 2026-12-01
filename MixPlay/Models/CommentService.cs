using MySql.Data.MySqlClient;

namespace MixPlay.Models;

// The service for the Comments table. Comments is linked to Users and to Songs
// with foreign keys, so here we also see a JOIN.

public class CommentService
{
    private readonly string _connectionString =
        "server=localhost;user id=root;password=1234;database=mixplay";

    // All the comments of one song, newest first, with the name of the writer (JOIN with Users)
    public List<Comment> GetComments(int songId)
    {
        List<Comment> comments = new List<Comment>();
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "SELECT c.Id, c.SongId, c.Text, c.Created, u.UserName " +
                     "FROM Comments c JOIN Users u ON c.UserId = u.Id " +
                     "WHERE c.SongId = @songId ORDER BY c.Created DESC, c.Id DESC";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@songId", songId);
        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            int id = Convert.ToInt32(reader["Id"]);
            string userName = reader.GetString("UserName");
            string text = reader.GetString("Text");
            DateTime created = Convert.ToDateTime(reader["Created"]);
            Comment comment = new Comment(songId, userName, text, created);
            comment.SetId(id);
            comments.Add(comment);
        }
        return comments;
    }

    // Adds a comment of the logged-in user. MySQL fills the date with NOW()
    public bool AddComment(int songId, int userId, string text)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "INSERT INTO Comments (SongId, UserId, Text, Created) " +
                     "VALUES (@songId, @userId, @text, NOW())";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@songId", songId);
        command.Parameters.AddWithValue("@userId", userId);
        command.Parameters.AddWithValue("@text", text);
        int rows = command.ExecuteNonQuery();
        return rows > 0;
    }
}
