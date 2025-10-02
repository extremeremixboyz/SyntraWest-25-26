using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalsApp
{
    internal class Animal
    {
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }

        private string _Legcount;
        public string LegCount
        {
            get
            {
                return _Legcount;
            }
            set
            {
                if (value <= 1)
                {
                    throw new LegException("Leg count must be greater than 1");
                }
                _Legcount = value;


            }
        }
        public string Color { get; set; }

        public GetAge()
        {
            
        }
    }
}
