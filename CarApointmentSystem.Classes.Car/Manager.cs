using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApointmentSystem.Classes
{
    public class Manager : User
    {
        public static readonly Manager admin = new Manager
        {
           Name = "Durdali",
           Surname = "Küp",
           UserName = "admin",
           Password = "12345",
        };

    }
}
