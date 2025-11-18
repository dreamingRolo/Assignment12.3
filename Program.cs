/*(#1047) You are given a string s consisting of lowercase English letters. 
 * A duplicate removal consists of choosing two adjacent and equal letters and 
 * removing them.
We repeatedly make duplicate removals on s until we no longer can.
Return the final string after all such duplicate removals have been made. 
It can be proven that the answer is unique.
Example 1:
Input: s = "abbaca"
Output: "ca"
Explanation:
For example, in "abbaca" we could remove "bb" since the letters are adjacent and 
equal, and this is the only possible move. The result of this move is that the 
string is "aaca", of which only "aa" is possible, so the final string is "ca".
Example 2:
Input: s = "azxxzy"
Output: "ay"
*/

public class Solution
{
    public string RemoveDuplicates(string s)
    {
        char[] arr = s.ToCharArray();
        int i = 0;   // write pointer

        foreach (char c in arr)
        {
            arr[i] = c; // write character

            // check if duplicate with previous char
            if (i > 0 && arr[i] == arr[i - 1])
            {
                i -= 2;  // undo previous char + current char
            }

            i++; // move write pointer forward
        }

        return new string(arr, 0, i);
    }
}

class Program
{ 
    static void Main(string[] args)
    {
            Solution solution = new Solution();

            string s1 = "abbaca";
            string s2 = "azxxzy";
            string s3 = "aabbccddeeff";
            string s4 = "abcd";

            Console.WriteLine($"Input: {s1}   Output: {solution.RemoveDuplicates(s1)}");  // ca
            Console.WriteLine($"Input: {s2}   Output: {solution.RemoveDuplicates(s2)}");  // ay
            Console.WriteLine($"Input: {s3}   Output: {solution.RemoveDuplicates(s3)}");  // (empty)
            Console.WriteLine($"Input: {s4}   Output: {solution.RemoveDuplicates(s4)}");  // abcd
        
    }
}

