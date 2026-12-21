namespace CSDZ3;

public class Palindrome
{
    public int Value;
    
    public static bool IsPalindrome(int number)
    {
       
        if (number < 0)
            return false;

        int original = number;
        int reversed = 0;
        
        while (number != 0)
        {
            reversed = reversed * 10 + number % 10;
            number /= 10;
        }

        return original == reversed;
    }
    
    
}