// Задание 3.3, вариант 16

Console.Write("Введите x (в радианах): ");
double x = double.Parse(Console.ReadLine());

Console.Write("Введите количество членов ряда n: ");
int n = int.Parse(Console.ReadLine());

double sum = 0;

for (int k = 0; k < n; k++)
{
    double term = Math.Sin((2 * k + 1) * x) / (2 * k + 1);
    sum += term;
}

Console.WriteLine("Сумма = " + sum);