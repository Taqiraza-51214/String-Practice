//using System;
//public class Solution

//{
//    public string LargestOddNumber(string s)
//    {
//        for (int i = s.Length - 1; i >= 0; i--)
//        {
//            int digit = s[i] - '0';
//            if (digit % 2 == 1)  
//            {
//                return s.Substring(0, i + 1);
//            }
//        }
//        return "";
//    }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        var sol = new Solution();
//        string result = sol.LargestOddNumber("5347");
//        Console.WriteLine(result);   
//    }
//}

//  Input: s = "0214638" Output: "21463" Explanation: The odd numbers formed by the string are → 1, 3, 21, 63, 463, 1463, 21463. We can't use numbers starting with 0, so the largest valid odd number is 21463.


using System;

public class Solution
{
    public string LargestOddNumber(string s)
    {
        for (int i = s.Length - 1; i >= 0; i--)
        {
            int digit = s[i] - '0';

            if (digit % 2 == 1)          // check odd
            {
                string sub = s.Substring(0, i + 1);

                // skip leading zero case
                if (sub[0] == '0')
                    return sub.TrimStart('0');

                return sub;
            }
        }

        return "";
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        var sol = new Solution();
        string result = sol.LargestOddNumber("0214638");
        Console.WriteLine(result);  // prints 21463  
    }
}
