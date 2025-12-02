namespace Tools;

public class String
{
    public static void InputMessage(string message, out int output)
    {
        output = 0;
        bool valid = false;
        do
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            try
            {
                output = int.Parse(input);
                valid = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        } while (!valid);
    }
    
    public static void InputMessage(string message, out long output)
    {
        output = 0;
        bool valid = false;
        do
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            try
            {
                output = long.Parse(input);
                valid = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        } while (!valid);
    }
    
    public static void InputMessage(string message, out float output)
    {
        output = 0.0f;
        bool valid = false;
        do
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            try
            {
                output = float.Parse(input);
                valid = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        } while (!valid);
    }
    
    public static void InputMessage(string message, out double output)
    {
        output = 0.0;
        bool valid = false;
        do
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";
            try
            {
                output = double.Parse(input);
                valid = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        } while (!valid);
    }
}