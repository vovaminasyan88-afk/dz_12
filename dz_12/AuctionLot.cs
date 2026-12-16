using System;

namespace AuctionSimulation
{
    public class AuctionLot
    {
        public string Name { get; }
        public decimal CurrentPrice { get; private set; }

        // название лота
        public event Action<string, decimal, string> PriceChanged;

        public AuctionLot(string name, decimal startPrice)
        {
            Name = name;
            CurrentPrice = startPrice;
        }
        
        public void PlaceBid(Bidder bidder, decimal newPrice)
        {
            Console.WriteLine($"{bidder.Name} делает ставку: {newPrice:F2}");

            if (newPrice <= CurrentPrice)
            {
                Console.WriteLine($"Ставка не принята. Сумма должна быть выше {CurrentPrice:F2}.");
                return;
            }

            CurrentPrice = newPrice;

            
            PriceChanged?.Invoke(Name, CurrentPrice, bidder.Name);
        }
    }
}