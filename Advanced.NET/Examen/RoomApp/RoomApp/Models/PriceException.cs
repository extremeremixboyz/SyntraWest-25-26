using System;



namespace RoomApp.Models
{
    public class PriceException : Exception
    {
        public PriceException() : base("PricePerHour cannot be negative.") { }
        public PriceException(string message) : base(message) { }
        public PriceException(string message, Exception innerException) : base(message, innerException) { }
    }
}