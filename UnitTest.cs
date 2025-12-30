using System;
using System.Numerics;
using System.Text;

namespace TestProgramsC_
{
    public class Tests
    {
        // Level 1 – Basic Programs

        [Test]
        // 1. Reverse a String
        //➝ Input: "Hello" → Output: "olleH"
        //➝ Variants: without using built-in functions.

        public static void RevStrTest()
        {
            string input = "Hello";


            // Validate input
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("String cannot be empty.");
                return;
            }

            try
            {
                string reversed = ReverseString.ReverseStringWhile(input); //while
                //string reversed = ReverseString.ReverseStringFor(input); //for
                //string reversed = ReverseString.ReverseStringwithInbuiltMethod(input); //inbuilt

                Console.WriteLine("Reversed string: " + reversed);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        [Test]
        //2. Check if String is Palindrome
        //➝ Input: "madam" → Output: True.
        public static void PalindromeCheck()
        {
            string userInput = "madam";

            try
            {
                if (PalindromeChecker.IsPalindrome(userInput))
                    Console.WriteLine("The string is a palindrome.");
                else
                    Console.WriteLine("The string is NOT a palindrome.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

        }

        [Test]
        //5. Fibonacci Series
        //➝ Input: 7 → Output: 0 1 1 2 3 5 8.
        public static void FiboTest()
        {
            Console.Write("Enter the number of terms: ");
            string input = "7";

            // Validate input
            if (!int.TryParse(input, out int terms) || terms < 0)
            {
                Console.WriteLine("Invalid input. Please enter a non-negative integer.");
                return;
            }

            FibonacciSeries.PrintFibonacci(terms);
        }

        [Test]
        //3. Swap Two Numbers Without Third Variable
        //➝ Input: a=5, b=10 → Output: a=10, b=5.
        public static void Swap2Num()
        {
            int a = 5;
            int b = 10;

            Console.WriteLine($"\nBefore Swap: a = {a}, b = {b}");

            // Swap without third variable using arithmetic
            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine($"After Swap:  a = {a}, b = {b}");
        }

        [Test]
        //4. Factorial of a Number
        //➝ Input: 5 → Output: 120 (5×4×3×2×1).
        public static void Factorial()
        {
            string input = "5";

            // Validate input
            if (!int.TryParse(input, out int number) || number < 0)
            {
                Console.WriteLine("Invalid input. Please enter a non-negative integer.");
                return;
            }

            // Calculate factorial
            BigInteger result = 1;
            for (int i = 2; i <= number; i++)
            {
                result *= i;
            }

            // Display result
            Console.WriteLine($"Factorial of {number} is: {result}");

        }




        //Level 2 – Intermediate Programs
        [Test]
        //1. Check if Number is Prime
        //➝ Input: 7 → Output: Prime.
        //➝ Good to show loop efficiency.
        public static void PrimeNum()
        {
            int number = 7;

            bool isPrime = PrimeChecker.IsPrime(number);
            if (isPrime)
                Console.WriteLine($"{number} is a prime number.");
            else
                Console.WriteLine($"{number} is not a prime number.");

            bool isEfficient = PrimeChecker.IsPrimeEfficient(number, out int efficientLoops);
            bool isNaive = PrimeChecker.IsPrimeNaive(number, out int naiveLoops);


            Console.WriteLine($"Efficient method loops: {efficientLoops}");
            Console.WriteLine($"Naive method loops: {naiveLoops}");
        }

        [Test]
        //2. Find Largest and Smallest in Array
        //➝ Input: [5, 8, 2, 1, 9] → Output: min=1, max=9.
        public static void MinMaxArray()
        {
            int[] numbers = { 5, 8, 2, 1, 9 };
            if (numbers.Length == 0)
            {
                Console.WriteLine("Array is empty.");
                return;
            }

            int min = numbers[0];
            int max = numbers[0];
            foreach (int num in numbers)
            {
                if (num < min) min = num;
                if (num > max) max = num;
            }

            Console.WriteLine($"Minimum: {min}, Maximum: {max}");
        }

        [Test]
        //3. Count Occurrences of Each Character in a String
        //➝ Input: "automation" → Output: a-2, u-1, t-2 …
        public static void CharCount()
        {
            string input = "automation";
            var charCount = new Dictionary<char, int>();
            foreach (char c in input)
            {
                if (charCount.ContainsKey(c))
                    charCount[c]++;
                else
                    charCount[c] = 1;
            }

            Console.WriteLine("\nCharacter occurrences:");
            foreach (var kvp in charCount)
            {
                Console.WriteLine($"{kvp.Key} : {kvp.Value}");
            }
        }

        [Test]
        //4. Reverse Words in a Sentence
        //➝ Input: "Hello World" → Output: "World Hello".
        public static void ReverseWords()
        {
            string sentence = "Hello World";
            string[] words = sentence.Split(' ');
            Array.Reverse(words);
            string reversedSentence = string.Join(' ', words);
            Console.WriteLine("Reversed sentence: " + reversedSentence);
        }

        [Test]
        //5. Check if Number is Armstrong(Sum of digits to power of number of digits = number)
        //➝ Input: 153 → 1³ + 5³ + 3³ = 153 → Output: True.
        public static void Armstrong1()
        {
            int number = 153;
            int sum = 0;
            int temp = number;
            int digits = number.ToString().Length;
            while (temp > 0)
            {
                int digit = temp % 10;
                sum += (int)Math.Pow(digit, digits);
                temp /= 10;
            }

            if (sum == number)
                Console.WriteLine($"{number} is an Armstrong number.");
            else
                Console.WriteLine($"{number} is not an Armstrong number.");

        }

        [Test]
        public static void Armstrong2()
        {
            int number = 153;

            // Check Armstrong condition 
            if (number < 0)
                Console.WriteLine("Armstrong numbers are non-negative"); // Armstrong numbers are non-negative 
            string numStr = number.ToString();
            int numDigits = numStr.Length;
            int sum = 0;
            foreach (char digitChar in numStr)
            {
                int digit = digitChar - '0';
                // Use Math.Pow to raise digit to the power of numDigits 
                sum += (int)Math.Pow(digit, numDigits);
            }

            if (sum == number)
                Console.WriteLine($"{number} is an Armstrong number.");
            else Console.WriteLine($"{number} is NOT an Armstrong number.");
        }



        // Level 3 – Advanced / Common in QA Rounds

        [Test]
        //1. Remove Duplicate Characters from String
        // ➝ Input: "aabbcc" → Output: "abc".
        public static void RemoveDuplicates()
        {
            string input = "aabbcc";
            HashSet<char> seen = new HashSet<char>();
            StringBuilder result = new StringBuilder();
            foreach (char c in input)
            {
                if (!seen.Contains(c))
                {
                    seen.Add(c);
                    result.Append(c);
                }
            }

            Console.WriteLine("String after removing duplicates: " + result.ToString());
        }

        [Test]
        //2. Find Second Largest Number in an Array
        //➝ Input: [2, 5, 8, 3, 7] → Output: 7.
        public static void SecondLargest()
        {
            int[] numbers = { 2, 5, 8, 3, 7 };
            if (numbers.Length < 2)
            {
                Console.WriteLine("Array must have at least two elements.");
                return;
            }

            int first = int.MinValue;
            int second = int.MinValue;
            foreach (int num in numbers)
            {
                if (num > first)
                {
                    second = first;
                    first = num;
                }
                else if (num > second && num != first)
                {
                    second = num;
                }
            }

            if (second == int.MinValue)
                Console.WriteLine("There is no second largest number.");
            else
                Console.WriteLine("The second largest number is: " + second);
        }

        [Test]
        //3. Check for Anagrams
        //➝ Input: "listen", "silent" → Output: True.
        //➝ Often asked to test string manipulation logic.
        public static void AnagramCheck()
        {
            string str1 = "listen";
            string str2 = "silent";

           //  str1 = new string(str1.ToLower().Where(c => !char.IsWhiteSpace(c)).ToArray());
           //  str2 = new string(str2.ToLower().Where(c => !char.IsWhiteSpace(c)).ToArray());

           //  var sorted1 = str1.OrderBy(c => c).ToArray();
           //  var sorted2 = str2.OrderBy(c => c).ToArray();

            if (str1.Length != str2.Length)
            {
                Console.WriteLine("The strings are NOT anagrams.");
                return;
            }

            char[] charArray1 = str1.ToCharArray();
            char[] charArray2 = str2.ToCharArray();
            Array.Sort(charArray1);
            Array.Sort(charArray2);
            
            if (new string(charArray1) == new string(charArray2))
                    Console.WriteLine("The strings are anagrams.");
            else
                Console.WriteLine("The strings are NOT anagrams.");
        }

        [Test]
        //4. Find Missing Number in an Array(1 to N)
        //➝ Input: [1, 2, 4, 5, 6] → Output: 3.
        //➝ Can solve with sum formula or XOR.
        public static void MissingNumber_SumFormula()
        {
            int[] numbers = { 1, 2, 4, 5, 6 };
            int n = numbers.Length + 1; // Since one number is missing
            int expectedSum = n * (n + 1) / 2;
            int actualSum = 0;
            foreach (int num in numbers)
            {
                actualSum += num;
            }

            int missingNumber = expectedSum - actualSum;
            Console.WriteLine("The missing number is: " + missingNumber);
        }

        [Test]
        public static void MissingNumber_XOR()
        {
            int[] numbers = { 1, 2, 4, 5, 6 };
            int n = numbers.Length + 1; // Since one number is missing
            int xorFull = 0;
            for (int i = 1; i <= n; i++)
            {
                xorFull ^= i;
            }

            int xorArray = 0;
            foreach (int num in numbers)
            {
                xorArray ^= num;
            }

            int missingNumber = xorFull ^ xorArray;
            Console.WriteLine("The missing number is: " + missingNumber);
        }


        [Test]
        //5. Count Vowels and Consonants
        //➝ Input: "Playwright" → Output: vowels=3, consonants=7.
        public static void VowelConsonantCount()
        {
            string input = "Playwright";
            int vowels = 0;
            int consonants = 0;
            foreach (char c in input.ToLower())
            {
                if (char.IsLetter(c))
                {
                    if ("aeiou".Contains(c))
                        vowels++;
                    else
                        consonants++;
                }
            }

            Console.WriteLine($"Vowels: {vowels}, Consonants: {consonants}");
        }

        [Test]
        public static void AllCharacterTypeCount()
        {
            string input = "Play wright123!";

            int vowels = 0;
            int consonants = 0;
            int digits = 0;
            int spaces = 0;
            int specialChars = 0;
            foreach (char c in input.ToLower())
            {
                if (char.IsLetter(c))
                {
                    if ("aeiou".Contains(c))
                        vowels++;
                    else
                        consonants++;
                }
                else if (char.IsDigit(c))
                {
                    digits++;
                }
                else if (char.IsWhiteSpace(c))
                {
                    spaces++;
                }
                else
                {
                    specialChars++;
                }
            }

            Console.WriteLine(
                $"Vowels: {vowels}, Consonants: {consonants}, Digits: {digits}, Spaces: {spaces}, Special Characters: {specialChars}");

        }

        // Bonus / Occasionally Asked:

        [Test]
        //1. Sort array without using built-in methods.
        public static void SortArray()
        {
            int[] numbers = { 5, 2, 8, 1, 4 };
            // Bubble Sort
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                for (int j = 0; j < numbers.Length - i - 1; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        // Swap
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("Sorted array: " + string.Join(", ", numbers));
        }

        //Selection Sort Implementation
        [Test]
        public static void SelectionSortArray()
        {
            int[] numbers = { 5, 2, 8, 1, 4 };
            for (int i = 0; i < numbers.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < numbers.Length; j++)
                {
                    if (numbers[j] < numbers[minIndex])
                    {
                        minIndex = j;
                    }
                }

                // Swap
                int temp = numbers[i];
                numbers[i] = numbers[minIndex];
                numbers[minIndex] = temp;
            }

            Console.WriteLine("Sorted array: " + string.Join(", ", numbers));
        }

        [Test]
        //Quick Sort Implementation
        public static void QuickSortArray()
        {
            int[] numbers = { 5, 2, 8, 1, 4 };
            void QuickSort(int[] arr, int low, int high)
            {
                if (low < high)
                {
                    int pi = Partition(arr, low, high);
                    QuickSort(arr, low, pi - 1);
                    QuickSort(arr, pi + 1, high);
                }
            }
            int Partition(int[] arr, int low, int high)
            {
                int pivot = arr[high];
                int i = (low - 1);
                for (int j = low; j < high; j++)
                {
                    if (arr[j] < pivot)
                    {
                        i++;
                        // Swap arr[i] and arr[j]
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
                // Swap arr[i + 1] and arr[high] (or pivot)
                int temp1 = arr[i + 1];
                arr[i + 1] = arr[high];
                arr[high] = temp1;
                return i + 1;
            }
            QuickSort(numbers, 0, numbers.Length - 1);
            Console.WriteLine("Sorted array: " + string.Join(", ", numbers));
        }

        [Test]
        //Merge Sort Implementation
        public static void MergeSortArray()
        {
            int[] numbers = { 5, 2, 8, 1, 4 };
            void MergeSort(int[] arr, int left, int right)
            {
                if (left < right)
                {
                    int mid = left + (right - left) / 2;
                    MergeSort(arr, left, mid);
                    MergeSort(arr, mid + 1, right);
                    Merge(arr, left, mid, right);
                }
            }
            void Merge(int[] arr, int left, int mid, int right)
            {
                int n1 = mid - left + 1;
                int n2 = right - mid;
                int[] L = new int[n1];
                int[] R = new int[n2];
                for (int i = 0; i < n1; i++)
                    L[i] = arr[left + i];
                for (int j = 0; j < n2; j++)
                    R[j] = arr[mid + 1 + j];
                int k = left;
                int iIndex = 0, jIndex = 0;
                while (iIndex < n1 && jIndex < n2)
                {
                    if (L[iIndex] <= R[jIndex])
                    {
                        arr[k] = L[iIndex];
                        iIndex++;
                    }
                    else
                    {
                        arr[k] = R[jIndex];
                        jIndex++;
                    }
                    k++;
                }
                while (iIndex < n1)
                {
                    arr[k] = L[iIndex];
                    iIndex++;
                    k++;
                }
                while (jIndex < n2)
                {
                    arr[k] = R[jIndex];
                    jIndex++;
                    k++;
                }
            }
            MergeSort(numbers, 0, numbers.Length - 1);
            Console.WriteLine("Sorted array: " + string.Join(", ", numbers));
        }

        [Test]
        //Heap Sort Implementation
        public static void HeapSortArray()
        {
            int[] numbers = { 5, 2, 8, 1, 4 };
            void Heapify(int[] arr, int n, int i)
            {
                int largest = i;
                int left = 2 * i + 1;
                int right = 2 * i + 2;
                if (left < n && arr[left] > arr[largest])
                    largest = left;
                if (right < n && arr[right] > arr[largest])
                    largest = right;
                if (largest != i)
                {
                    int swap = arr[i];
                    arr[i] = arr[largest];
                    arr[largest] = swap;
                    Heapify(arr, n, largest);
                }
            }
            int n = numbers.Length;
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(numbers, n, i);
            for (int i = n - 1; i >= 0; i--)
            {
                int temp = numbers[0];
                numbers[0] = numbers[i];
                numbers[i] = temp;
                Heapify(numbers, i, 0);
            }
            Console.WriteLine("Sorted array: " + string.Join(", ", numbers));
        }

        [Test]
        //Insertion Sort Implementation
        public static void InsertionSortArray()
        {
            int[] numbers = { 5, 2, 8, 1, 4 };
            for (int i = 1; i < numbers.Length; i++)
            {
                int key = numbers[i];
                int j = i - 1;
                while (j >= 0 && numbers[j] > key)
                {
                    numbers[j + 1] = numbers[j];
                    j--;
                }
                numbers[j + 1] = key;
            }
            Console.WriteLine("Sorted array: " + string.Join(", ", numbers));
        }

        [Test]
        //Counting Sort Implementation
        public static void CountingSortArray()
        {
            int[] numbers = { 5, 2, 8, 1, 4 };
            int max = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                    max = numbers[i];
            }
            int[] count = new int[max + 1];
            for (int i = 0; i < numbers.Length; i++)
            {
                count[numbers[i]]++;
            }
            int index = 0;
            for (int i = 0; i < count.Length; i++)
            {
                while (count[i] > 0)
                {
                    numbers[index++] = i;
                    count[i]--;
                }
            }
            Console.WriteLine("Sorted array: " + string.Join(", ", numbers));
        }

        [Test]
        //Radix Sort Implementation
        public static void RadixSortArray()
        {
            int[] numbers = { 170, 45, 75, 90, 802, 24, 2, 66 };
            int GetMax(int[] arr)
            {
                int max = arr[0];
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] > max)
                        max = arr[i];
                }
                return max;
            }
            void CountSort(int[] arr, int exp)
            {
                int n = arr.Length;
                int[] output = new int[n];
                int[] count = new int[10];
                for (int i = 0; i < n; i++)
                    count[(arr[i] / exp) % 10]++;
                for (int i = 1; i < 10; i++)
                    count[i] += count[i - 1];
                for (int i = n - 1; i >= 0; i--)
                {
                    output[count[(arr[i] / exp) % 10] - 1] = arr[i];
                    count[(arr[i] / exp) % 10]--;
                }
                for (int i = 0; i < n; i++)
                    arr[i] = output[i];
            }
            int maxNumber = GetMax(numbers);
            for (int exp = 1; maxNumber / exp > 0; exp *= 10)
            {
                CountSort(numbers, exp);
            }
            Console.WriteLine("Sorted array: " + string.Join(", ", numbers));
        }

        [Test]
        //2. Find duplicates in an array.
        public static void FindDuplicates()
        {
            int[] numbers = { 1, 2, 3, 2, 4, 5, 1 };
            HashSet<int> seen = new HashSet<int>();
            HashSet<int> duplicates = new HashSet<int>();
            foreach (int num in numbers)
            {
                if (seen.Contains(num))
                {
                    duplicates.Add(num);
                }
                else
                {
                    seen.Add(num);
                }
            }

            Console.WriteLine("Duplicate numbers: " + string.Join(", ", duplicates));
        }

        [Test]
        //3. Reverse number (e.g., 1234 → 4321).
        public static void ReverseNumber()
        {
            int number = 1234;
            int reversed = 0;
            while (number > 0)
            {
                int digit = number % 10;
                reversed = reversed * 10 + digit;
                number /= 10;
            }
            Console.WriteLine("Reversed number: " + reversed);
        }

        [Test]
        //4. Sum of digits of a number.
        public static void SumOfDigits()
        {
            int number = 1234;
            int sum = 0;
            while (number > 0)
            {
                int digit = number % 10;
                sum += digit;
                number /= 10;
            }
            Console.WriteLine("Sum of digits: " + sum);
        }


        [Test]
        //5. Print patterns (pyramid, stars)
        public static void PrintStarPattern()
        {
            int rows = 5;
            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }

                Console.WriteLine();
            }
        }

        [Test]
        public static void PrintPyramidPattern()
        {
            int rows = 5;
            for (int i = 1; i <= rows; i++)
            {
                // Print spaces
                for (int j = i; j < rows; j++)
                {
                    Console.Write(" ");
                }

                // Print stars
                for (int k = 1; k <= (2 * i - 1); k++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

        }
    }
}