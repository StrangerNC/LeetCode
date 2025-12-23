public class Solution
{
    public int Divide(int dividend, int divisor)
    {
        if (dividend == int.MinValue && divisor == -1)
            return int.MaxValue;

        bool negative = (dividend < 0) ^ (divisor < 0);

        if (dividend > 0) dividend = -dividend;
        if (divisor > 0) divisor = -divisor;

        int result = 0;

        while (dividend <= divisor)
        {
            int temp = divisor;
            int multiple = 1;


            while (temp >= (int.MinValue >> 1) && dividend <= (temp << 1))
            {
                temp <<= 1;
                multiple <<= 1;
            }

            dividend -= temp;
            result += multiple;
        }

        return negative ? -result : result;
    }
}

public static class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(new Solution().Divide(10, 2));
    }
}