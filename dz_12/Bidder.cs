using System;

namespace AuctionSimulation
{
    public class Bidder
    {
        public string Name { get; }

        public Bidder(string name)
        {
            Name = name;
        }

        public void OnPriceChanged(string lotName, decimal newPrice, string bidderName)
        {
            // Уведомляем только если ставку сделал кто-то другой
            if (bidderName != Name)
            {
                Console.WriteLine($"[{Name}]: Новая ставка на '{lotName}' - " +
                                  $"{newPrice:F2} (от {bidderName}).");
            }
        }

        // Подписка 
        public void Subscribe(AuctionLot lot)
        {
            lot.PriceChanged += OnPriceChanged;
            Console.WriteLine($"Участник '{Name}' подписался на лот.");
        }

        // Отписка 
        public void Unsubscribe(AuctionLot lot)
        {
            lot.PriceChanged -= OnPriceChanged;
            Console.WriteLine($"Участник '{Name}' отписался от лота.");
        }
    }
}