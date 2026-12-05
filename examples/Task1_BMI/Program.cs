Console.Write("Введите вес (кг): ");
double ves = double.Parse(Console.ReadLine());
Console.Write("Введите рост (м): ");
double rost = double.Parse(Console.ReadLine());
double imt = ves / (rost * rost);
Console.WriteLine($"ИМТ: {Math.Round(imt, 2)}");
if (imt < 18.5)
{
    Console.WriteLine("Недостаточный вес");
    Console.WriteLine("Наберите вес");
}
else if (imt >= 18.5 && imt <= 24.9)
{
    Console.WriteLine("Нормальный вес");
    Console.WriteLine("Ничего не делайте");
}
else if (imt >= 25 && imt <= 29.9)
{
    Console.WriteLine("Избыточный вес");
    Console.WriteLine("Сбросьте вес");
}
else
{
    Console.WriteLine("Ожирение");
    Console.WriteLine("Обратитесь к врачу");
}