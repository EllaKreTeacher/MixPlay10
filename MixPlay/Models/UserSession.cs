namespace MixPlay.Models;

// Who is logged in right now. AddScoped gives every visitor their own copy.
// It lives in the server's memory, so F5 (a new connection) logs the user out.

public class UserSession
{
    private User? currentUser;

    public void LogIn(User user)
    {
        currentUser = user;
    }

    public void LogOut()
    {
        currentUser = null;
    }

    public bool IsLoggedIn()
    {
        return currentUser != null;
    }

    public bool IsAdmin()
    {
        if (currentUser == null)
        {
            return false;
        }
        else
        {
            return currentUser.GetIsAdmin();
        }
    }

    public string GetUserName()
    {
        if (currentUser == null)
        {
            return "";
        }
        else
        {
            return currentUser.GetUserName();
        }
    }

    public int GetUserId()
    {
        if (currentUser == null)
        {
            return 0;
        }
        else
        {
            return currentUser.GetId();
        }
    }
}
