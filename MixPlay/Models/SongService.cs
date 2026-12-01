using MySql.Data.MySqlClient;

namespace MixPlay.Models;

// The service for the Songs table: search, one song, and likes.

public class SongService
{
    private readonly string _connectionString =
        "server=localhost;user id=root;password=1234;database=mixplay";

    // Songs whose title or artist contains the search text. An empty search returns all songs
    public List<Song> GetSongs(string search)
    {
        List<Song> songs = new List<Song>();
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "SELECT * FROM Songs WHERE Title LIKE @pattern OR Artist LIKE @pattern " +
                     "ORDER BY Likes DESC, Title";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@pattern", "%" + search + "%");
        using MySqlDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            songs.Add(ReadSong(reader));
        }
        return songs;
    }

    // Turns the current row of the reader into a Song object
    private Song ReadSong(MySqlDataReader reader)
    {
        string title = reader.GetString("Title");
        string artist = reader.GetString("Artist");
        int seconds = Convert.ToInt32(reader["Seconds"]);
        string cover = reader.GetString("Cover");
        Song song = new Song(title, artist, seconds, cover);
        song.SetId(Convert.ToInt32(reader["Id"]));
        song.SetLikes(Convert.ToInt32(reader["Likes"]));
        return song;
    }

    // One song by its Id, or null if there is no such song
    public Song? GetSongById(int id)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "SELECT * FROM Songs WHERE Id = @id";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using MySqlDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return ReadSong(reader);
        }
        else
        {
            return null;
        }
    }

    // Adds one like inside MySQL (Likes = Likes + 1)
    public bool AddLike(int id)
    {
        using MySqlConnection connection = new MySqlConnection(_connectionString);
        connection.Open();
        string sql = "UPDATE Songs SET Likes = Likes + 1 WHERE Id = @id";
        using MySqlCommand command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        int rows = command.ExecuteNonQuery();
        return rows > 0;
    }
}
