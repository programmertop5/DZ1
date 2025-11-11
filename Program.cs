using System;


namespace DZ1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\nChoose a task (0 – exit):");
                Console.WriteLine("1 – FizzBuzz");
                Console.WriteLine("2 – Percent");
                Console.WriteLine("3 – Four digits → number");
                Console.WriteLine("4 – Swap digits in 6-digit number");
                Console.WriteLine("5 – Date → season + day of week");
                Console.WriteLine("6 – Temperature converter");
                Console.WriteLine("7 – Even numbers");
                Console.WriteLine("8 – Armstrong number");
                Console.WriteLine("9 – Perfect number");
                Console.Write("Your choice: ");

                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1: FizzBuzz(); break;
                    case 2: Percent(); break;
                    case 3: FourDigits(); break;
                    case 4: SwapDigits(); break;
                    case 5: DateSeason(); break;
                    case 6: Temperature(); break;
                    case 7: EvenNumbers(); break;
                    case 8: Armstrong(); break;
                    case 9: PerfectNumber(); break;
                    case 0: return;
                    default:
                        Console.WriteLine("Invalid choice! Try again.");
                        break;
                }
            }
        }

        static void FizzBuzz()
        {
            Console.Write("Enter a number (1-100): ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number < 1 || number > 100)
            {
                Console.WriteLine("Error! Number is out of range (1–100).");
            }
            else if (number % 3 == 0 && number % 5 == 0)
            {
                Console.WriteLine("Fizz Buzz");
            }
            else if (number % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (number % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine("Result: {0}", number);
            }
        }

        static void Percent()
        {
            Console.Write("Enter a number: ");
            double value = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter percent: ");
            double percent = Convert.ToDouble(Console.ReadLine());

            double result = value * percent / 100;
            Console.WriteLine("Result: {0}", result);
        }

        static void FourDigits()
        {
            Console.Write("Enter 4 digits separated by commas: ");
            string input = Console.ReadLine();
            input = input.Replace(",", "");
            int number = Convert.ToInt32(input);
            Console.WriteLine("Result: {0}", number);
        }

        static void SwapDigits()
        {
            Console.Write("Enter a 6-digit number: ");
            string number = Console.ReadLine();

            if (number.Length != 6)
            {
                Console.WriteLine("Error! The number is not 6 digits.");
                return;
            }

            Console.Write("Enter the first digit position to swap (1–6): ");
            int i = Convert.ToInt32(Console.ReadLine()) - 1;
            Console.Write("Enter the second digit position to swap (1–6): ");
            int j = Convert.ToInt32(Console.ReadLine()) - 1;

            char[] digits = number.ToCharArray();
            char temp = digits[i];
            digits[i] = digits[j];
            digits[j] = temp;

            Console.WriteLine("Result: {0}", new string(digits));
        }

        static void DateSeason()
        {
            Console.Write("Month (1-12): ");
            int month = Convert.ToInt32(Console.ReadLine());

            string season = month switch
            {
                12 or 1 or 2 => "Winter",
                3 or 4 or 5 => "Spring",
                6 or 7 or 8 => "Summer",
                9 or 10 or 11 => "Autumn",
                _ => "Error"
            };

            Console.Write("Day of the week (1-Mon, 2-Tue, ..., 7-Sun): ");
            int day = Convert.ToInt32(Console.ReadLine());

            string dayName = day switch
            {
                1 => "Monday",
                2 => "Tuesday",
                3 => "Wednesday",
                4 => "Thursday",
                5 => "Friday",
                6 => "Saturday",
                7 => "Sunday",
                _ => "Error"
            };

            Console.WriteLine("Season: {0}, Day of the week: {1}", season, dayName);
        }

        static void Temperature()
        {
            Console.Write("Enter temperature: ");
            double temp = Convert.ToDouble(Console.ReadLine());
            Console.Write("Choose (1 – to Fahrenheit, 2 – to Celsius): ");
            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                double k = temp * 1.8 + 32;
                Console.WriteLine("Result: {0} °F", k);
            }
            else if (choice == 2)
            {
                double m = (temp - 32) / 1.8;
                Console.WriteLine("Result: {0} °C", m);
            }
            else
            {
                Console.WriteLine("Error! Choose 1 or 2.");
            }
        }

        static void EvenNumbers()
        {
            Console.Write("Enter the first number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the second number: ");
            int b = Convert.ToInt32(Console.ReadLine());

            int start = Math.Min(a, b);
            int end = Math.Max(a, b);

            Console.WriteLine("Even numbers from {0} to {1}:", start, end);
            for (int i = start; i <= end; i++)
            {
                if (i % 2 == 0)
                    Console.Write("{0} ", i);
            }
            Console.WriteLine();
        }

        static void Armstrong()
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            int temp = number;
            int digits = number.ToString().Length;

            while (temp > 0)
            {
                int n = temp % 10;
                int powered = (int)Math.Pow(n, digits); 
                sum = sum + powered;                     
                temp = temp / 10;
            }

            if (sum == number)
                Console.WriteLine("Result: Armstrong number!");
            else
                Console.WriteLine("Result: Not an Armstrong number.");
        }

        static void PerfectNumber()
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i < number; i++)
            {
                if (number % i == 0)
                    sum = sum + i;
            }

            if (sum == number)
                Console.WriteLine("Result: Perfect number!");
            else
                Console.WriteLine("Result: Not a perfect number.");
        }
    }
}
