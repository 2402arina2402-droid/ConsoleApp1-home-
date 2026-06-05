namespace ConsoleApp1_home_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //task 1
            Console.WriteLine("Enter a number from 1 to 100: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number < 1 || number > 100)
            {
                Console.WriteLine("Error! Number must be between 1 and 100.");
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
                Console.WriteLine(number);
            }

            // task 2
            Console.WriteLine("Enter value: ");
            double value = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter percent: ");
            double percent = Convert.ToDouble(Console.ReadLine());

            double result = value * percent / 100;

            Console.WriteLine("Result = " + result);


            // task 3
            Console.Write("Enter first digit: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second digit: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter third digit: ");
            int c = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter fourth digit: ");
            int d = Convert.ToInt32(Console.ReadLine());

            int num = a * 1000 + b * 100 + c * 10 + d;

            Console.WriteLine("Number = " + num);


            // task 4
            Console.Write("Enter 6-digit number: ");
            string number1 = Console.ReadLine();

            if (number1.Length != 6)
            {
                Console.WriteLine("Error! Number must be 6 digits.");
                return;
            }

            Console.Write("Enter first position (1-6): ");
            int pos1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second position (1-6): ");
            int pos2 = Convert.ToInt32(Console.ReadLine());

            char[] arr = number1.ToCharArray();

            char temp = arr[pos1 - 1];
            arr[pos1 - 1] = arr[pos2 - 1];
            arr[pos2 - 1] = temp;

            Console.WriteLine("Result: " + new string(arr));


            // task 5
            Console.Write("Enter date (dd.MM.yyyy): ");
            DateTime date = Convert.ToDateTime(Console.ReadLine());

            string season;

            if (date.Month == 12 || date.Month == 1 || date.Month == 2)
                season = "Winter";
            else if (date.Month >= 3 && date.Month <= 5)
                season = "Spring";
            else if (date.Month >= 6 && date.Month <= 8)
                season = "Summer";
            else
                season = "Autumn";

            string day = date.DayOfWeek.ToString();

            Console.WriteLine(season + " " + day);


            // task 6
            Console.Write("Enter temperature value: ");
            double tem = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Choose conversion:");
            Console.WriteLine("1 - Fahrenheit to Celsius");
            Console.WriteLine("2 - Celsius to Fahrenheit");

            int choice = Convert.ToInt32(Console.ReadLine());

            double res;

            if (choice == 1)
            {
                res = (temp - 32) * 5 / 9;
                Console.WriteLine("Result in Celsius: " + result);
            }
            else if (choice == 2)
            {
                result = (tem * 9 / 5) + 32;
                Console.WriteLine("Result in Fahrenheit: " + result);
            }
            else
            {
                Console.WriteLine("Invalid choice");
            }


            // task 7
            Console.Write("Enter first number: ");
            int f = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            int g = Convert.ToInt32(Console.ReadLine());
            if (f > g)
            {
                int t = f;
                f = g;
                g = t;
            }

            for (int i = f; i <= g; i++)
            {
                if (i % 2 == 0)
                {
                    Console.Write(i + " ");
                }
            }


            // task 8
            Console.Write("Enter number: ");
            int numb = Convert.ToInt32(Console.ReadLine());

            string text = numb.ToString();
            int length = text.Length;

            int sum = 0;

            for (int i = 0; i < length; i++)
            {
                int digit = text[i] - '0';
                sum += (int)Math.Pow(digit, length);
            }
            if (sum == numb)
                Console.WriteLine("Armstrong number");
            else
                Console.WriteLine("Not Armstrong number");

            // task 9
            Console.Write("Enter number: ");
            int numberr = Convert.ToInt32(Console.ReadLine());

            int summ = 0;

            for (int i = 1; i < number; i++)
            {
                if (numberr % i == 0)
                {
                    summ += i;
                }
            }

            if (summ == numberr)
                Console.WriteLine("Perfect number");
            else
                Console.WriteLine("Not perfect number");
        }
    }
}
