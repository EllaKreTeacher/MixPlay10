namespace MixPlay.Models;

// Checks a comment before it is saved. The requirements ask for validation
// of ALL the input in the site, not only of the users.

public class CommentValidator
{
    // Not empty, and at most 200 characters (like the Text column)
    public static string CheckText(string text)
    {
        if (text.Trim() == "")
        {
            return "Please write a comment";
        }
        if (text.Length > 200)
        {
            return "A comment can have at most 200 characters";
        }
        return "";
    }
}
