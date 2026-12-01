namespace MixPlay.Models;

// A comment on a song. One object = one row in the Comments table,
// together with the name of the user who wrote it (from a JOIN with Users).

public class Comment
{
    private int id;
    private int songId;
    private string userName;
    private string text;
    private DateTime created;

    public Comment(int songId, string userName, string text, DateTime created)
    {
        this.songId = songId;
        this.userName = userName;
        this.text = text;
        this.created = created;
    }

    public int GetId()
    {
        return id;
    }
    public void SetId(int id)
    {
        this.id = id;
    }

    public int GetSongId()
    {
        return songId;
    }
    public void SetSongId(int songId)
    {
        this.songId = songId;
    }

    public string GetUserName()
    {
        return userName;
    }
    public void SetUserName(string userName)
    {
        this.userName = userName;
    }

    public string GetText()
    {
        return text;
    }
    public void SetText(string text)
    {
        this.text = text;
    }

    public DateTime GetCreated()
    {
        return created;
    }
    public void SetCreated(DateTime created)
    {
        this.created = created;
    }
}
