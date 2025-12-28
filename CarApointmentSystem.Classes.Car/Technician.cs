using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CarApointmentSystem.Classes
{
    public class Technician : User
    {

        public Technician(string name,string surname,string username,string password) 
        {
            Name= name;
            Surname= surname;
            UserName= username;
            Password= password;
        }

        public static readonly Technician technician =
                new Technician("Ahmet", "Palamut", "tech1", "tech0101");


        public override string ToString()
        {
            return UserName + "-" + Name + "-" + Surname;
        }
    }

}

