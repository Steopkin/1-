using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata.Ecma335;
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
    //RandNumber();

    static void RandNumber()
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
/*
int[] grades = { 2, 3, 5, 4, 5 };
for (int i =0; i < grades.Length; i++)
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
Console.WriteLine("sum= "+ sum);
*/


// Задача 2: Дан массив оценок за четверть.
// Вывести средний балл,
// лучшую оценку,
// количество пятёрок.

int[] grades = { 2, 3, 5, 4, 5,6,7,5,3,4,6,2,3,5 };
PrintGrades(grades);
CountGrades(grades);
CountBest(grades);
Count5(grades);
static void PrintGrades(int[] grades)
{
    foreach (int grade in grades)
    {
        Console.WriteLine(grade + " ");
    }
    Console.WriteLine();
}

static void CountGrades(int[] grades)
{
    int sum1 = 0;
    foreach (int grade in grades)
    {
        
        sum1 += grade;
    }
        Console.WriteLine((double)sum1 / grades.Length);
    
        
}
static void CountBest(int[] grades)
{
    int best = grades[0];

    foreach(int grade in grades)
    {
        if(grade > best)
        {
            best = grade;
        }
    }
    Console.WriteLine("Лучшая оценка " + best);
}

static void Count5(int[] grades)
    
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
