namespace MixPlay.Models;

// A song in the catalog. One object = one row in the Songs table.
// cover is the image file name in wwwroot/images.

public class Song
{
    private int id;
    private string title;
    private string artist;
    private int seconds;
    private string cover;
    private int likes;

    public Song(string title, string artist, int seconds, string cover)
    {
        this.title = title;
        this.artist = artist;
        this.seconds = seconds;
        this.cover = cover;
    }

    public int GetId()
    {
        return id;
    }
    public void SetId(int id)
    {
        this.id = id;
    }

    public string GetTitle()
    {
        return title;
    }
    public void SetTitle(string title)
    {
        this.title = title;
    }

    public string GetArtist()
    {
        return artist;
    }
    public void SetArtist(string artist)
    {
        this.artist = artist;
    }

    public int GetSeconds()
    {
        return seconds;
    }
    public void SetSeconds(int seconds)
    {
        if (seconds > 0)
        {
            this.seconds = seconds;
        }
    }

    public string GetCover()
    {
        return cover;
    }
    public void SetCover(string cover)
    {
        this.cover = cover;
    }

    public int GetLikes()
    {
        return likes;
    }
    public void SetLikes(int likes)
    {
        if (likes >= 0)
        {
            this.likes = likes;
        }
    }

    // 183 seconds -> "3:03"
    public string GetDurationText()
    {
        int minutes = seconds / 60;
        int rest = seconds % 60;
        if (rest < 10)
        {
            return minutes + ":0" + rest;
        }
        else
        {
            return minutes + ":" + rest;
        }
    }
}
