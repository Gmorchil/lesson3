namespace Lesson6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //დავალება 2

            //    int score1 = ReadScore(1);
            //    int score2 = ReadScore(2);
            //    int score3 = ReadScore(3);

            //    double average = CalculateAverage(score1, score2, score3);
            //    string grade = GetGrade(average);
            //    string status = IsPassed(average) ? "Passed" : "Failed";

            //    Console.WriteLine($"Average Score: {average:F2}");
            //    Console.WriteLine($"Grade: {grade}");
            //    Console.WriteLine($"Status: {status}");
            //}

            //static int ReadScore(int examNumber)
            //
            //    bool IsValidScore(int value)
            //    {
            //        return value >= 0 && value <= 100;
            //    }

            //    while (true)
            //    {
            //        Console.Write($"Please, enter {examNumber}-th exam score (0-100): ");

            //        if (int.TryParse(Console.ReadLine(), out int score) && IsValidScore(score))
            //        {
            //            return score;
            //        }

            //        Console.WriteLine("Wrong score, please try again.");
            //    }
            //}


            //static double CalculateAverage(int a, int b, int c)
            //{
            //    return (a + b + c) / 3.0;
            //}

            //static string GetGrade(double score)
            //{
            //    if (score >= 91) return "A";
            //    if (score >= 81) return "B";
            //    if (score >= 71) return "C";
            //    if (score >= 61) return "D";
            //    if (score >= 51) return "E";
            //    return "F";
            //}

            //static bool IsPassed(double score)
            //{
            //    return score >= 51;
            //}

            //დავალება 2



        Console.Write("enter a number: ");
            int number = int.Parse(Console.ReadLine());


            bool IsPositive(int n) => n > 0;

            Console.WriteLine(IsEven(number) ? "even" : "odd");
            Console.WriteLine(IsPrime(number) ? "prime" : "not prime");
            Console.WriteLine($"number of digits: {CountDigits(number)}");
            Console.WriteLine($"reversed: {ReverseNumber(number)}");
            Console.WriteLine(IsPositive(number) ? "positive" : "not positive");
        }

        static bool IsEven(int n) => n % 2 == 0;

        static bool IsPrime(int n)
        {
            if (n < 2) return false;

            for (int i = 2; i <= n / i; i++)
            {
                if (n % i == 0) return false;
            }

            return true;
        }

        static int CountDigits(int n)
        {
            int count = 0;

            do
            {
                count++;
                n /= 10;
            } while (n != 0);

            return count;
        }

        static string ReverseNumber(int n)
        {
            string digits = Math.Abs((long)n).ToString();
            string reversed = "";

            for (int i = digits.Length - 1; i >= 0; i--)
            {
                reversed += digits[i];
            }

            return n < 0 ? "-" + reversed : reversed;


        }
    }
}

