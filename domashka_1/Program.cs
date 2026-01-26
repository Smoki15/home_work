//using System;
//using System.Text.RegularExpressions;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("write sum: ");
//        double amount = double.Parse(Console.ReadLine());

//        Console.Write("есть ли карта лояльности (yes/no): ");
//        string CardInput = Console.ReadLine().ToLower();

//        int sumDiscountPercent = 0;
//        int carDiscountPercent = 0;

//        if (amount >= 1001 && amount <= 5000)
//            sumDiscountPercent += 5;
//        else if (amount >= 5001 && amount <= 10000)
//            sumDiscountPercent += 10;
//        else if (amount >= 10000)
//            sumDiscountPercent += 15;

//        if (CardInput == "yes")
//            carDiscountPercent += 5;

//        int total = sumDiscountPercent + carDiscountPercent;

//        if (total > 20)
//            total = 20;

//        double sumDiscountAmount = amount * sumDiscountPercent / 100;
//        double carDiscountAmount = amount * carDiscountPercent / 100;
//        double totalDiscountAmount = amount * total / 100;
//        double finalprice = amount - totalDiscountAmount;

//        Console.WriteLine($"Сумма покупки: {amount.ToString()} мон.");

//        if (sumDiscountPercent > 0)
//            Console.WriteLine($"Скидка по сумме ({sumDiscountPercent}%): -{sumDiscountAmount.ToString()} мон.");
//        else
//            Console.WriteLine("Скидка по сумме (0%):   -0,00 мон.");

//        if(carDiscountPercent > 0)
//            Console.WriteLine($"Бонус по карте (5%):    -{carDiscountAmount.ToString()} мон.");
//        else
//            Console.WriteLine("Бонус по карте (0%):    -0,00 мон.");

//        Console.WriteLine("---------------------------------------");
//        Console.WriteLine($"Общая скидка:           {total}%");
//        Console.WriteLine($"Итоговая сумма:         {finalprice.ToString()} мон.");
//        Console.WriteLine("=======================================");

//    }
//}