using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CarApointmentSystem.Classes
{
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string District { get; set; }
        public string Postalcode { get; set; }

        public string Wholeaddress;
    }
}
