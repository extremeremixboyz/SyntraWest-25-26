using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomApp.Models
{
    public class ReservationCollection<TReservation> where TReservation : Reservation, new()
    {
        public List<Client> Clients { get; set; }
        public List<Room> Rooms { get; set; }

        // Reservations (List<TReservation>) 
        public List<TReservation> Reservations { get; set; }   

        public ReservationCollection()
        {
            Clients = new List<Client>()
            {
                new Client() {ID = 1, FirstName = "Arne",  LastName = "Claerhout" },
                new Client() {ID = 2, FirstName = "Jan",  LastName = "Smit" },
                new Client() {ID = 3, FirstName = "Wim",  LastName = "Focketyn" },
                new Client() {ID = 4, FirstName = "Ellen",  LastName = "De Lange" },
                new Client() {ID = 5, FirstName = "Guido",  LastName = "Vandam" },
            };
            Rooms = new List<Room>()
            {
                new Room() {ID = 1, Name = "De Linde", Location = "Brugge", PricePerHour = 15 },
                new Room() {ID = 2, Name = "De Stek", Location = "Kortrijk", PricePerHour = 25 },
                new Room() {ID = 3, Name = "De Heide", Location = "Brugge", PricePerHour = 30 },
                new Room() {ID = 4, Name = "De Mere", Location = "Kortrijk", PricePerHour = 17.5M },
            };
            Reservations = new List<TReservation>();
        }

        // Voegt een nieuwe reservatie toe aan de lijst.
        public void AddReservation(TReservation reservation)
        {
            if (reservation == null)
                throw new ArgumentNullException(nameof(reservation));

            // (Optionele simpele validaties)
            if (!Rooms.Any(r => r.ID == reservation.RoomID))
                throw new ArgumentException($"RoomID {reservation.RoomID} bestaat niet.", nameof(reservation));
            if (!Clients.Any(c => c.ID == reservation.ClientID))
                throw new ArgumentException($"ClientID {reservation.ClientID} bestaat niet.", nameof(reservation));
            if (reservation.End <= reservation.Start)
                throw new ArgumentException("End moet later zijn dan Start.", nameof(reservation));

            Reservations.Add(reservation);
        }

        // Maakt een nieuwe reservatie aan en voegt deze toe.
        // Let op: De basisclass Reservation heeft geen 'ID' property; parameter ID wordt daarom niet gebruikt.
        public void AddNewReservation(int ID, int roomID, int clientID, DateTime start, DateTime end, string comment)
        {
            var reservation = new TReservation
            {
                RoomID = roomID,
                ClientID = clientID,
                Start = start,
                End = end,
                Comment = comment
            };

            AddReservation(reservation);
        }

        public IEnumerable<string> GetReservationsForToday()
        {
            return null;
        }

        public IEnumerable<string> GetReservationCountPerRoom()
        {
            return null;
        }

        public IEnumerable<string> GetClientsStartingWithLetterA()
        {
            return null;
        }

        public IEnumerable<string> GetExpensiveRooms()
        {
            return null;
        }

        public IEnumerable<string> GetReservationCosts()
        {
            return null;
        }
    }
}
