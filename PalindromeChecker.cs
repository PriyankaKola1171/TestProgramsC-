using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProgramsC_
{
    public class PalindromeChecker
    {
        // Method to check if a string is a palindrome
        public static bool IsPalindrome(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false; // Empty or whitespace-only strings are not considered palindromes

            // Remove spaces and punctuation, convert to lowercase
            char[] filteredChars = Array.FindAll(input.ToLower().ToCharArray(), char.IsLetterOrDigit);

            int left = 0;
            int right = filteredChars.Length - 1;

            while (left < right)
            {
                if (filteredChars[left] != filteredChars[right])
                    return false;
                left++;
                right--;
            }
            return true;
        }

    }
}
