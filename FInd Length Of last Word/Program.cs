
public class Program
{
    public static void Main(String[] args)
    {
        Console.WriteLine(LengthOfString("hello world  hh ")); //output 2
    }
    private static int LengthOfString(string s)
    {
        int length = 0;
        int i=s.Length-1;
        // Skip trailing spaces
        while (i >= 0 && s[i] == ' ')
        {
            i--;
        }
        // Count the last word's length
        while (i >= 0 && s[i] != ' ')
        {
            length++;
            i--;
        }

        return length;
    }
}