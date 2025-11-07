//using System.ComponentModel.Design;

//int number = int.Parse(Console.ReadLine());
//if (number > 0)
//{
//    Console.WriteLine("Число положительное");
//}
//else if (number == 0)
//{
//    Console.WriteLine("Число ноль");
//}
//else
//{
//    Console.WriteLine("Число отрицательное");
//}

//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());
//int z = (x > y) ? (x + y) : (x - y);

string namegame = Console.ReadLine().ToLower();
switch (namegame) {
    case "minecraft":
        Console.WriteLine("Ваша игра - minecraft");
        break;
    case "dota dwa":
        Console.WriteLine("Ваша игр - dota dwa");
        break;
       
}

