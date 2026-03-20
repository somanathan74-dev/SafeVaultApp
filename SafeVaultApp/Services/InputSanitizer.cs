using System.Text.RegularExpressions;

namespace Services;
public static class InputSanitizer
{
    public static string Sanitize(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return Regex.Replace(input, "<.*?>", string.Empty);
    }
}
