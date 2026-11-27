using System.Text;

{
    Console.OutputEncoding = Encoding.UTF8;
}


/*
ExamapleWithoutArray();
ExampleWithArray();

static void ExamapleWithoutArray()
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

static void ExampleWithArray()
{
    int[] grades = { 5, 4, 5, 3, 4, 7 };
    Console.WriteLine(grades[grades.Length - 1]);

    for (int i = 0; i < grades.Length; i++)
    {
        Console.WriteLine(i + " элемент: " + grades[i]);
    }


    /*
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


        string[] days = {"Пн", "Вт"  };
        double[] counters = { 3.4, 2.5, 1.1234 };
    }

    static int Calculate(int grade1, int grade2)
    {
        int sum = grade1 + grade2;
        return sum;
    }
    */

    // Задача 1: Пользователь вводит 6 оценок с клавиатуры, программа сохраняет их в массив и выводит в обратном порядке.
    RandNumber();

    static void RandNumber()
    {

        int[] number = new int[6];
        number[0] = Convert.ToInt32(Console.ReadLine());
        number[1] = Convert.ToInt32(Console.ReadLine());
        number[2] = Convert.ToInt32(Console.ReadLine());
        number[3] = Convert.ToInt32(Console.ReadLine());
        number[4] = Convert.ToInt32(Console.ReadLine());
        number[5] = Convert.ToInt32(Console.ReadLine());

        for (int i = number.Length - 1; i >= 0; i--)
        {
            Console.WriteLine(i + "число" + number[i]);
        }

    }
