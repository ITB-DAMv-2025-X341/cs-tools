namespace Tools;

public class Int
{
    public static bool IsNatural(int number)
    {
        return number > 0;
    }

    public static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    public static bool TryToParse(string number, out int output)
    {
        output = 0;
        try
        {
            output = int.Parse(number);
            return true;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        return false;
    }
}