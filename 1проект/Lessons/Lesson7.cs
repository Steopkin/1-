namespace _1проект.Lessons
{
    // Урок 7. Массивы: создание, индексы, перебор циклами for и foreach, массивы в методах
    internal static class Lesson7
    {
        // ---------- Теория и примеры ----------

        // Пример: зачем нужны массивы. Без массива под каждую оценку приходится заводить отдельную переменную
        public static void ExampleWithoutArray()
        {
            int grade1 = 5;
            int grade2 = 4;
            int grade3 = 5;
            int grade4 = 3;
            int grade5 = 4;
            int grade6 = 7;

            double average = Calculate(grade1, grade2) / 6.0;
            Console.WriteLine("Средний балл: " + average);
        }

        // Метод-помощник для примера без массива: складывает две оценки
        public static int Calculate(int grade1, int grade2)
        {
            int sum = grade1 + grade2;
            return sum;
        }

        // Пример: те же оценки, но в массиве. Последний элемент и перебор всех элементов циклом for
        public static void ExampleWithArray()
        {
            int[] grades = { 5, 4, 5, 3, 4, 7 };
            Console.WriteLine(grades[grades.Length - 1]);

            for (int i = 0; i < grades.Length; i++)
            {
                Console.WriteLine(i + " элемент: " + grades[i]);
            }
        }

        // Основы массивов: обращение по индексу, изменение элемента, длина массива,
        // создание пустого массива через new (элементы по умолчанию равны 0),
        // заполнение с клавиатуры, массивы других типов
        public static void ArrayBasics()
        {
            int[] grades = { 5, 4, 5, 3, 4, 7 };
            Console.WriteLine(grades[5]);
            Console.WriteLine(grades[0]);
            grades[3] = 9;
            Console.WriteLine(grades[3]);
            Console.WriteLine(grades.Length);

            int[] scores = new int[3];
            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine(i + " элемент: " + scores[i]);
            }
            scores[0] = Convert.ToInt32(Console.ReadLine());
            scores[1] = int.Parse(Console.ReadLine());
            scores[2] = 30;

            string[] days = { "Пн", "Вт" };
            double[] counters = { 3.4, 2.5, 1.1234 };
        }

        // Пример: изменение всех элементов массива в цикле for (каждую оценку увеличиваем на 2)
        // и подсчёт суммы элементов через цикл foreach
        public static void ChangeElementsAndSum()
        {
            int[] grades = { 2, 3, 5, 4, 5 };
            for (int i = 0; i < grades.Length; i++)
            {
                grades[i] = grades[i] + 2;
                Console.Write(grades[i] + " ");
            }
            Console.WriteLine();

            int sum = 0;
            foreach (int i in grades)
            {
                sum += i;
                Console.Write(i + " ");
            }
            Console.WriteLine("sum= " + sum);
        }

        // Пример: обычная переменная передаётся в метод копией, а массив — ссылкой.
        // После вызова ChangeValues переменная a останется 5, а grades[0] станет 10
        public static void ValueVsReferenceExample()
        {
            int[] grades = { 2, 3, 5, 4, 5 };
            int a = 5;
            ChangeValues(a, grades);

            Console.WriteLine("а= " + a);
            Console.WriteLine("grades[0]= " + grades[0]);
        }

        // Метод-помощник: пытается изменить и число, и первый элемент массива
        public static void ChangeValues(int a, int[] grades)
        {
            a = 10;
            grades[0] = a;
        }

        // Пример: пользователь вводит слово, программа проверяет, есть ли оно в массиве продуктов
        public static void ContainsExample()
        {
            string[] items = { "apple", "cherry", "bread" };
            string value = Console.ReadLine();

            if (Contains(items, value) == true)
            {
                Console.WriteLine($"{value} найден");
            }
        }

        // Метод возвращает true, если value есть в массиве items, иначе false
        public static bool Contains(string[] items, string value)
        {
            foreach (string item in items)
            {
                if (item == value)
                {
                    return true;
                }
            }
            return false;
        }

        // ---------- Задачи ----------

        // Задача 1: пользователь вводит 6 оценок с клавиатуры,
        // программа сохраняет их в массив и выводит в обратном порядке
        public static void ReverseGrades()
        {
            int[] number = new int[12];

            for (int i = 0; i < number.Length; i++)
            {
                number[i] = Convert.ToInt32(Console.ReadLine());
            }

            for (int i = number.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(i + "число: " + number[i]);
            }
        }

        // Задача 2.1: дан массив оценок за четверть.
        // Вывести средний балл, лучшую оценку и количество пятёрок
        public static void QuarterGrades()
        {
            int[] grades = { 2, 3, 5, 4, 5, 6, 7, 5, 3, 4, 6, 2, 3, 5 };
            PrintGrades(grades);
            PrintAverageGrade(grades);
            PrintBestGrade(grades);
            PrintFivesCount(grades);
        }

        // Задача 2.2: выводит все оценки из массива
        public static void PrintGrades(int[] grades)
        {
            foreach (int grade in grades)
            {
                Console.WriteLine(grade + " ");
            }
            Console.WriteLine();
        }

        // Задача 2.3: считает и выводит средний балл
        public static void PrintAverageGrade(int[] grades)
        {
            int sum = 0;
            foreach (int grade in grades)
            {
                sum += grade;
            }
            Console.WriteLine((double)sum / grades.Length);
        }

        // Задача 2.4: находит и выводит лучшую (самую большую) оценку
        public static void PrintBestGrade(int[] grades)
        {
            int best = grades[0];

            foreach (int grade in grades)
            {
                if (grade > best)
                {
                    best = grade;
                }
            }
            Console.WriteLine("Лучшая оценка " + best);
        }

        // Задача 2.5: считает и выводит количество пятёрок
        public static void PrintFivesCount(int[] grades)
        {
            int fives = 0;
            foreach (int grade in grades)
            {
                if (grade == 5)
                {
                    fives++;
                }
            }
            Console.WriteLine("пятерки  = " + fives);
        }
    }
}
