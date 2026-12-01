namespace MixPlay.Models;

// A user of the site. One object = one row in the Users table.

public class User
{
    private int id;
    private string userName;
    private string email;
    private string password;
    private bool isAdmin;

    public User(string userName, string email, string password, bool isAdmin)
    {
        this.userName = userName;
        this.email = email;
        this.password = password;
        this.isAdmin = isAdmin;
    }

    public int GetId()
    {
        return id;
    }
    public void SetId(int id)
    {
        this.id = id;
    }

    public string GetUserName()
    {
        return userName;
    }
    public void SetUserName(string userName)
    {
        this.userName = userName;
    }

    public string GetEmail()
    {
        return email;
    }
    public void SetEmail(string email)
    {
        this.email = email;
    }

    public string GetPassword()
    {
        return password;
    }
    public void SetPassword(string password)
    {
        this.password = password;
    }

    public bool GetIsAdmin()
    {
        return isAdmin;
    }
    public void SetIsAdmin(bool isAdmin)
    {
        this.isAdmin = isAdmin;
    }
}
