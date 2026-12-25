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
    if (number == 0)
    {
        number = 1;
    }
    Console.WriteLine("Number = " + number);
    return number;
}

// --------------------------------------------

int[] aa = { 1, 2, 3 };
int[] bb = aa;
bb[0] = 99;
Console.WriteLine("aa[0] = "+ aa[0]);
Console.WriteLine("[0] = "+ bb[0]);

int[] grades = { 7, 8, 9 };
Replace(grades);
Console.WriteLine("Снаружи массива: "+grades[0]);


static void Replace(int[] grades)
{
    grades[0] = 6;
    Console.WriteLine("Внутри массива: "+ grades[0]);
}

// ----------------------------------------
// Задание 2: Написать static void AddToAll(int[] arr, int bonus),
// который прибавляет bonus к каждому элементу.
// Проверить снаружи, что массив изменился.

int[] numbers = { 5, 7, 9 };
AddToAll(numbers, 9);
foreach(int number in numbers)
{
    Console.WriteLine("Число с бонусом " + number);
}
static void AddToAll(int[] arr, int bonus)
    
{
    for (int i = 0; i < arr.Length; i++) 
    {
        arr[i] += bonus;
    }
}

// ---------------------------------------

int u = 11;
int k = 8;
Swap(ref u, ref k);
Console.WriteLine($"Swap снаружи: {u} --- {k}");

static void Swap(ref int u, ref int k)
{
    // вариант А
    int i = k - u;
    u = i + u;
    k = k - i;
    Console.WriteLine($"Swap внутри : {u} --- {k}");

    // вариант B
    /*
    int tmp = u;
    u = k;
    k = tmp;
    */
}

// Задание 3: Написать static void TakeDamage(ref int health, int damage) :
// уменьшает здоровье на damage , но не ниже 0. В основной программе: health = 30 ,
// удары по 12 в цикле while (health > 0) с выводом здоровья после каждого удара.

int health = 321;
int damage = 50;

while (health != 0)
{
    TakeDamage(ref health, damage);
    Console.WriteLine("доровье хп" + health);
}

static void TakeDamage(ref int health,int damage)
{
    if (health < damage)
    {
        health = 0;

    }
    else
    {
        health -= damage;
    }
    

}

//-----------------------------
Console.WriteLine("Enter a number: ");
string input = Console.ReadLine();

if (int.TryParse(input, out int number))
{
    Console.WriteLine("You entered: " + number);
}
else
{
    Console.WriteLine("Error ");
}

int aaaa = 5;
Numdfdf(out aaaa);

static void Numdfdf(out int num)
{
    num = 7;
}
