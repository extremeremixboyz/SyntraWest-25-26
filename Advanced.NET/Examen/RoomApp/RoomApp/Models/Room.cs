using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomApp.Models
{
    public class Room
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }

        private decimal _pricePerHour;
        public decimal PricePerHour
        {
            get => _pricePerHour;
            set
            {
                if (value < 0)
                    throw new PriceException("PricePerHour cannot be negative.");
                _pricePerHour = value;
            }
        }
    }
}
