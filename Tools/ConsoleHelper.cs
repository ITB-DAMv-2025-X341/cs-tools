namespace Tools;

public class ConsoleHelper
{
    /**
     * Prints a message to the console using a 24-bit color specified as a hex string.
     * Supports modern terminals that recognize ANSI escape codes.
     *
     * @param message The text message to print.
     * @param hex A string representing the color in hexadecimal format (#RRGGBB).
     *            If the string is invalid, the message is printed in the default color.
     */
    public static void WriteLineWithColor(string message, string hex)
    {
        if (hex.StartsWith("#")) hex = hex.Substring(1);
        if (hex.Length != 6)
        {
            Console.WriteLine(message);
            return;
        }

        int r = Convert.ToInt32(hex.Substring(0, 2), 16);
        int g = Convert.ToInt32(hex.Substring(2, 2), 16);
        int b = Convert.ToInt32(hex.Substring(4, 2), 16);
        
        Console.Write($"\u001b[38;2;{r};{g};{b}m");
        Console.Write(message);
        Console.WriteLine("\u001b[0m");
    }

    public static void WriteWithColor(string message, string hex)
    {
        if (hex.StartsWith("#")) hex = hex.Substring(1);
        if (hex.Length != 6)
        {
            Console.WriteLine(message);
            return;
        }

        int r = Convert.ToInt32(hex.Substring(0, 2), 16);
        int g = Convert.ToInt32(hex.Substring(2, 2), 16);
        int b = Convert.ToInt32(hex.Substring(4, 2), 16);
        
        Console.Write($"\u001b[38;2;{r};{g};{b}m");
        Console.Write(message);
        Console.Write("\u001b[0m");
    }
}