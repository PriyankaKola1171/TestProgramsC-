using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProgramsC_
{
    public class PrimeChecker
    {
        public static bool IsPrime(int num)
        {
            if (num <= 1) return false;
            if (num == 2) return true;
            if (num % 2 == 0) return false;

            int boundary = (int)Math.Sqrt(num);

            for (int i = 3; i <= boundary; i += 2)
            {
                if (num % i == 0)
                    return false;
            }

            return true;
        }

        public static bool IsPrimeEfficient(int num, out int loopCount)
        {
            loopCount = 0;
            if (num <= 1) return false;
            if (num == 2) return true;
            if (num % 2 == 0) return false;

            int boundary = (int)Math.Sqrt(num);
            for (int i = 3; i <= boundary; i += 2)
            {
                loopCount++;
                if (num % i == 0)
                    return false;
            }

            return true;
        }

        public static bool IsPrimeNaive(int num, out int loopCount)
        {
            loopCount = 0;
            if (num <= 1) return false;

            for (int i = 2; i < num; i++)
            {
                loopCount++;
                if (num % i == 0)
                    return false;
            }

            return true;
        }
    }
}
