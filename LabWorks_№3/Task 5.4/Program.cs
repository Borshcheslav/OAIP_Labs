Console.WriteLine("Введите сумму покупки:");
double sum = double.Parse(Console.ReadLine());

double discount = 0;

if (sum > 5000)
    discount = 0.10;
else if (sum > 1000)
    discount = 0.05;

double total = Math.Round(sum * (1 - discount), 2);

Console.WriteLine($"Сумма к оплате: {total:F2} руб.");

Console.WriteLine("Введите внесенную сумму:");
double payment = double.Parse(Console.ReadLine());

if (payment == total)
{
    Console.WriteLine("Спасибо!");
}
else if (payment > total)
{
    Console.WriteLine($"Возьмите сдачу: {payment - total:F2} руб.");
}
else
{
    Console.WriteLine($"Требуется доплатить: {total - payment:F2} руб.");
}
