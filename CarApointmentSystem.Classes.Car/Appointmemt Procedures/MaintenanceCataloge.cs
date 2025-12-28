using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApointmentSystem.Classes
{
    public class MaintenanceCataloge
    {
        public static List<Maintenance> MaintenancesItems = new()
        {
            new Maintenance("Oil Filter",800),
            new Maintenance("Break Control",500),
            new Maintenance("Motor Maintenance",1000)
        };

    }
}
