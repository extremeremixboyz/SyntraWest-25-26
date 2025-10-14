using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomApp.Models
{
    public class Reservation
    {
        public int RoomID { get; set; }

        private DateTime _start;
        private DateTime _end;

        public DateTime Start
        {
            get => _start;
            set
            {
                if (_end != default && value >= _end)
                    throw new ArgumentException("Start must be before End.");
                _start = value;
            }
        }

        public DateTime End
        {
            get => _end;
            set
            {
                if (_start != default && value <= _start)
                    throw new ArgumentException("End must be after Start.");
                _end = value;
            }
        }

        public int ClientID { get; set; }
        public string? Comment { get; set; }
    }
}
