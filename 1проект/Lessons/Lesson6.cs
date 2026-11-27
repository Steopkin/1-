using System.Text;

namespace _1проект.Lessons
{
    // Урок 6. Виды методов: исполнитель, исполнитель-приёмник, информатор, универсал
    internal static class Lesson6
    {
        // Пример урока: вызовы методов всех видов
        public static void MethodKindsDemo()
        {
            // Исполнитель (пример есть в уроке 5)
            Lesson5.PrintMenu();

            // Исполнитель-приёмник
            Sum(10, 20);

            // Информатор: результат можно сохранить в переменную
            string pass = GetProgramVersion();
            int userId = GetUserId();
            Console.WriteLine(userId);

            // Универсал
            int n = 10;
            int result = AddNumbers(n, 20);
            Console.WriteLine(result);
        }

        // Пример вызова решённых заданий урока
        public static void TasksDemo()
        {
            ShowLoading();

            DrawHealthBar(3, 5);
            Console.WriteLine();

            string pin = GeneratePinCode();
            Console.WriteLine(pin);
            Console.WriteLine(GeneratePinCode());

            // Переменные типа bool (логический тип): принимают только true или false
            bool isEven = true;
            bool isActive = false;
            bool isCritical = false;
            int damage = 20;
            Console.WriteLine(CalculateDamage(damage, isCritical));
        }

        // ---------- Виды методов ----------

        // Метод "Исполнитель-приёмник" - принимает данные (параметры) извне
        // и выполняет логику, используя принятые данные.
        // Принимает два числа и выводит их сумму.
        // С двумя параметрами; ничего не возвращает
        public static void Sum(int a, int b)
        {
            int sum = a + b;
            Console.WriteLine($"Sum: {sum}");
        }

        // Метод "Информатор" - сообщает и передаёт наружу данные указанного возвращаемого типа (в данном случае - string).
        // Если вызвать этот метод, то он сообщает текущую версию программы.
        // Без параметров; возвращает данные типа string
        public static string GetProgramVersion()
        {
            Console.WriteLine("fsfsfs");
            Console.WriteLine("fsfsfs");
            Console.WriteLine("fsfsfs");
            Console.WriteLine("fsfsfs");

            string password = "2234";
            return password;
        }

        // Метод "Информатор": сообщает id пользователя.
        // Без параметров; возвращает данные типа int
        public static int GetUserId()
        {
            int userId = 123;
            int sum = userId + 20;
            return sum;
        }

        // Метод "Универсал" - и принимает данные (параметры), и возвращает данные указанного типа.
        // Принимает два числа, складывает их и возвращает результат в виде числа
        public static int AddNumbers(int a, int b)
        {
            int result = a + b;
            return result;
        }

        // Метод "Универсал" с массивом в параметре: считает, сколько пользователей в массиве
        public static int CountAllUsers(string[] users)
        {
            int count = 0;
            foreach (string user in users)
            {
                count++;
            }
            return count;
        }

        // ---------- Задания ----------

        // Задание 1 «Экран загрузки»: метод ShowLoading() имитирует загрузку игры.
        // Выводит текст «Загрузка», затем в цикле 3 раза дописывает точку с небольшой паузой
        // (System.Threading.Thread.Sleep(500);). В конце выводит «Готово!»
        public static void ShowLoading()
        {
            Console.Write("Загрузка");
            for (int t = 1; t < 4; t++)
            {
                Thread.Sleep(1000);
                Console.Write(".");
            }
            Console.WriteLine("Готово!");
        }

        // Задание 2 «Индикатор здоровья»: метод DrawHealthBar(int currentHp, int maxHp)
        // рисует в консоли полоску жизни персонажа из символов '♥'.
        // Например, если currentHp = 3, а maxHp = 5, метод выведет: [ ♥ ♥ ♥ · · ]
        public static void DrawHealthBar(int currentHp, int maxHp)
        {
            Console.OutputEncoding = Encoding.UTF8; // чтобы символ ♥ правильно отображался в консоли

            Console.Write('[');
            for (int b = 0; b < currentHp; b++)
            {
                Console.Write('♥');
            }
            for (int x = 0; x < maxHp - currentHp; x++)
            {
                Console.Write('·');
            }
            Console.Write(']');
        }

        // Задание 3 «Генератор пароля из 4 цифр»: метод GeneratePinCode() генерирует 4 случайные цифры,
        // склеивает их в одну строку (например, "0492") и возвращает эту строку наружу.
        // Результат (пароль) вывести в консоль
        public static string GeneratePinCode()
        {
            string password = "";
            Random rand = new Random();
            for (int a = 1; a < 5; a++)
            {
                int randomNumber = rand.Next(0, 10);
                Console.WriteLine(randomNumber);
                password = password + randomNumber;
            }
            return password;
        }

        // Задание 4 «Критический урон»: метод CalculateDamage(int baseDamage, bool isCritical).
        // Если параметр isCritical равен true, метод возвращает удвоенный урон.
        // Если false — возвращает обычный базовый урон.
        // Нужно вывести результат (урон) наружу
        public static int CalculateDamage(int baseDamage, bool isCritical)
        {
            // TODO: задание не дорешено — дописать проверку isCritical через if
            return 0;
        }
    }
}
