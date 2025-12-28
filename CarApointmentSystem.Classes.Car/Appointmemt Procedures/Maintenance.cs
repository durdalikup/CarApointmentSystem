using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApointmentSystem.Classes
{
    public class Maintenance
    {
        // Müşterinin alacak olduğu servisin özelliklerinin içerdiği sınıf

        public int Price { get; set; }
        public string Type { get; set; }
        public string Technician { get; set; }

        public string Report {  get; set; }

        public Maintenance(string type,int price) 
        {
            Type=type;
            Price=price;
        }
        public override string ToString()
        {
            return Type + "-" + Price;
        }
    }
}
