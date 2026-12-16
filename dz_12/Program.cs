using System;

namespace AuctionSimulation
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("--- Аукцион начинается! ---");

            // Создаём лот
            var lot = new AuctionLot("Старинная ваза", 1000.00m);
            Console.WriteLine($"Лот: '{lot.Name}'. Начальная цена: {lot.CurrentPrice:F2}");
            Console.WriteLine();

            // Создаём участников
            var ivan = new Bidder("Иван");
            var petr = new Bidder("Петр");
            var anna = new Bidder("Анна");

          
            ivan.Subscribe(lot);
            petr.Subscribe(lot);
            anna.Subscribe(lot);
            Console.WriteLine();

           
            lot.PlaceBid(ivan, 1200.00m);
            Console.WriteLine();

            lot.PlaceBid(petr, 1150.00m);   
            Console.WriteLine();

            lot.PlaceBid(anna, 1500.00m);
            Console.WriteLine();

            lot.PlaceBid(petr, 1700.00m);
            Console.WriteLine();

            Console.WriteLine($"--- Аукцион завершён. Текущая ставка: {lot.CurrentPrice:F2} ---");
            Console.ReadKey();
        }
    }
}