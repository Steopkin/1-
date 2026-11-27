namespace _1проект.Lessons
{
    // Урок 5. Методы: параметры, повторное использование кода
    internal static class Lesson5
    {
        // Пример урока: приветствие, ввод двух чисел и вывод суммы,
        // красиво разделённые линиями с помощью методов
        public static void MethodsDemo()
        {
            PrintLine('-', 50);
            Console.WriteLine("   ДОБРО ПОЖАЛОВАТЬ");
            PrintLine('*', 50);

            Console.Write("Введите первое число: ");
            int a = int.Parse(Console.ReadLine());

            PrintLine('=', 20);

            Console.Write("Введите второе число: ");
            int b = int.Parse(Console.ReadLine());

            PrintLine('&', 20);
            Console.WriteLine("Сумма: " + (a + b));
            PrintLine('#', 20);

            PrintMenu();
            PrintMenu();

            PrintClientInfo(5, "Родион", 567575);
            PrintClientInfo(55, "John", 9797);
        }

        // Метод с параметрами: печатает линию из символа symbol длиной length
        public static void PrintLine(char symbol, int length)
        {
            for (int i = 0; i < length; i++)
            {
                Console.Write(symbol);
            }
            Console.WriteLine();
        }

        // Метод с несколькими параметрами разных типов: выводит информацию о клиенте
        public static void PrintClientInfo(int id, string name, int phone)
        {
            Console.WriteLine("Id клиента: " + id);
            Console.WriteLine("Имя: " + name);
            Console.WriteLine("Телефон: " + phone);
        }

        // Метод без параметров: печатает фиксированную линию-разделитель
        public static void PrintSeparator()
        {
            Console.WriteLine("=====================");
        }

        // Метод без параметров: печатает меню калькулятора
        public static void PrintMenu()
        {
            Console.WriteLine("1 - Сложить");
            Console.WriteLine("2 - Умножить");
            Console.WriteLine("0 - Выход");
        }

        // Задача: написать метод Greet(string name, int age),
        // который выводит «Привет, {подставить имя}! Тебе {подставить возраст} лет.»
        // Вызвать для трёх разных людей
        public static void GreetThreePeople()
        {
            Greet(17, "Stepa");
            Greet(25, "Sasha");
            Greet(9, "Misha");
        }

        // Метод с параметрами: здоровается с человеком по имени и возрасту
        public static void Greet(int age, string name)
        {
            Console.WriteLine($"Привет, {name} Тебе {age} лет");
        }

        // Пример: значение, которое метод возвращает через return, можно сохранить в переменную
        // или сразу вывести на экран
        public static void ReturnValueExample()
        {
            string returnedName = GreetAndReturnName(10, "Sveta");
            Console.WriteLine("Имя, которое мы вернули из метода: " + returnedName);

            string returnedName2;
            returnedName2 = GreetAndReturnName(20, "Anna");

            Console.WriteLine(GreetAndReturnName(30, "Victor"));
        }

        // Метод с возвращаемым значением: здоровается и возвращает имя наружу
        public static string GreetAndReturnName(int age, string name)
        {
            Console.WriteLine($"Привет, {name} Тебе {age} лет");
            return name;
        }

        // Пример: результат метода SquareArea можно сразу вывести, сохранить в переменную
        // и использовать в вычислениях
        public static void SquareAreaExample()
        {
            Console.WriteLine(SquareArea(100));
            int result;
            result = SquareArea(50);
            Console.WriteLine("Площадь квадрат: " + result);
            int number = 10;
            int sum = result + number;
        }

        // Метод с возвращаемым значением: считает площадь квадрата со стороной a
        public static int SquareArea(int a)
        {
            int area = a * a;
            return area;
        }
    }
}
