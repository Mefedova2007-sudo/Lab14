namespace Shmal_Zhadaev_ISP_232_Lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Задание 1.

            //int number = int.Parse(Console.ReadLine());
            //if (number % 2 != 1)
            //{
            //    Console.WriteLine("Число четное");
            //}
            //else
            //{
            //    Console.WriteLine("Число нечетное");
            //}

            //Задание 2.

            //int password_1 =int.Parse(Console.ReadLine());
            //int password_2 = int.Parse(Console.ReadLine());

            //if (password_1 != password_2)
            //{
            //    Console.WriteLine("Пароль не принят");
            //}
            //else
            //{
            //    Console.WriteLine("Пароль принят");
            //}

            //Задание 3.

            int number = int.Parse(Console.ReadLine());

            if (number / 1000 + number % 1000 == (number / 10) % 100 - (number / 10) % 10)
            {
                Console.WriteLine("ДА");
            }
            else
            {
                Console.WriteLine("НЕТ");
            }
        }
    }
}
