using System.Text;

{
    Console.OutputEncoding = Encoding.UTF8;
}

int a = 10;
int b = a;
b = 20;
Console.WriteLine(a);
Console.WriteLine(b);

//---------------------------------------------

int score = 5;
AddBonus(score);
Console.WriteLine("Снаружи: " + score);

static void AddBonus(int points)
{
    points += 10;
    Console.WriteLine("Внутри: " + points);
}

//----------------------------------------------
// Задание 1: Написать метод static void Reset(int number) , который присваивает number = 0 . 
// В основной программе завести int lives = 3; , вызвать Reset(lives) и
// вывести lives.Сначала предсказать вывод, потом запустить.

int lives = 3;
lives=Reset(lives);
Console.WriteLine("lives = " + lives);

static int Reset(int number)
{
    number = 0;
    Console.WriteLine("Number = " + number);
    return number;
}