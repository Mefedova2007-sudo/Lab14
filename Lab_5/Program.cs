//void Game()
//{
//    string myGame = "GTA 5";
//    Console.WriteLine(myGame);
//}
//Game();

//Console.Write("Введите свое имя: ");
//string? name = Console.ReadLine();
//Console.Write("введите ваш язык (русский, немецкий, английский): ");
//string language = Console.ReadLine()!.ToLower();
//void SayHelloRu() => Console.WriteLine($"Привет {name}!");
//void SayHelloEn() => Console.WriteLine($"Hello {name}!");
//void SayHelloDe() => Console.WriteLine($"Guten Tag {name}!");
//switch (language)
//{
//    case "английский": SayHelloEn(); break;
//    case "русский": SayHelloRu(); break;
//    case "немецкий": SayHelloDe(); break;
//    default: Console.WriteLine("Язык не найден!");
//        break;
//}

//void Print(string message)
//{
//    Console.WriteLine(message);
//}
//Print(message: "Привет");
//Console.WriteLine("Как тебя зовут?");
//Console.Write("Введите свое имя: ");
//string? name = Console.ReadLine();
//Print(message: $"Твое имя : {name}");

//void Sum(int x, int y) {
//    int result = x + y;
//    Console.WriteLine($"{x}+{y} = {result}");
//}
//Console.Write("Введите переменную x: ");
//int x = int.Parse(Console.ReadLine());
//Console.Write("Введите переменную y: ");
//int y = int.Parse(Console.ReadLine());
//Sum(x, y);

//void Name(string name, int age)
//{
//    Console.WriteLine($"Name: {name}, Age: {age}");
//}
//Console.Write("Введите свое имя: ");
//string name = Console.ReadLine();
//Console.Write("Введите свой возраст: ");
//int age = int.Parse(Console.ReadLine());
//Name(name,age);

//void Person(string name, int age = 18, string vuz = "ВФ ВолГУ") =>
//    Console.WriteLine($"Имя: {name}\nВозраст: {age}\nВуз: {vuz}");
//Person(name: "Иван");
//Person(name: "Олег", age:30);
//Person(name: "Саня", age: 20, vuz: "МГУ");

//string GetMessage()
//{
//    return "Hello";
//}
//Console.WriteLine(GetMessage());

//int Sum(int a, int b)
//{
//    return a + b;
//}
//Sum(10, 20);
//Console.WriteLine(Sum(10, 20));

//int number = int.Parse(Console.ReadLine());
//void CheckValue(int number)
//{
//    if (number < 0)
//    {
//        Console.WriteLine("Отрицательное число");
//        return;
//    }
//    Console.WriteLine("Положительное число");
//}
//CheckValue(number);

//string GetMessage()
//{
//    return "Hello";
//}
//void PrintMessage(string message)
//{
//    Console.WriteLine(message);
//}
//PrintMessage(GetMessage());

//string GetMessage() => "hello";
//int Sum(int x, int y) => x + y;

//string GetHello()
//{
//    return "Hello";
//    Console.WriteLine("After return");
//}
//void PrintPerson(string name, int age)
//{
//    if (age>120 || age < 1)
//    {
//        Console.WriteLine("Недопустимый возраст");
//        return;
//    }
//    Console.WriteLine($"Имя: {name}  Возраст: {age}");
//}
//PrintPerson(name: "Геральт", age: 64);
//PrintPerson(name: "Кенуэй", age: 1234);

//Random random = new Random();
//int number = random.Next(0, 100);
//Console.WriteLine($"Случайное число: {number}");
//double randomDouble = random.NextDouble();
//Console.WriteLine($"случайное число: {randomDouble}");

//void ShowWelcomeMessage() => Console.WriteLine("Добро пожаловать в консольный прогноз погоды!");
//void ShowGoodbyeMessage() => Console.WriteLine("Спасибо за использование нашего прогноза! Хорошего дня!");
//string GetWeather()
//{
//    string[] weathers = ["Солнечно", "Облачно", "Дождь", "Снег", "Гроза"];
//    Random random = new Random();
//    int index = random.Next(weathers.Length);
//    return weathers[index];
//}
//ShowWelcomeMessage();
//string currentWeather = GetWeather();
//Console.WriteLine($"Погода на сегодня: {currentWeather}");
//ShowGoodbyeMessage();

//int Factorial(int n)
//{
//    if (n == 1) return 1;
//    return n * Factorial(n - 1);
//}
//int factorial = Factorial(n:4);
//int factorial2 = Factorial(n:5);
//int factorial3 = Factorial(n:6);
//Console.WriteLine($"Факториал числа 4 = {factorial}");
//Console.WriteLine($"Факториал числа 5 = {factorial2}");
//Console.WriteLine($"Факториал числа 6 = {factorial3}");

