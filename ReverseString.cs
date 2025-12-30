using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProgramsC_
{
    public class ReverseString
    {
        public static string ReverseStringFor(string input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Input string cannot be null.");

            char[] chars = input.ToCharArray();
            string rev = "";

            for (int i = chars.Length - 1; i >= 0; i--)
            {
                rev += chars[i];
            }

            return rev;
        }

        public static string ReverseStringWhile(string input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
            
               
               char[] chars = input.ToCharArray();
               int left = 0;
               int right = chars.Length - 1;

               // Swap characters from both ends moving towards the center
               while (left < right)
               {
                   char temp = chars[left];
                   chars[left] = chars[right];
                   chars[right] = temp;

                   left++;
                   right--;
               }

               return new string(chars);
        }

        public static string ReverseStringwithInbuiltMethod(string input)
        {
            char[] charArray =  input.ToCharArray();

            // 2. Use Array.Reverse() method
            Array.Reverse(charArray);

            // 3. Convert the reversed char array back to a string
            return new string(charArray);
        }
    }
}
