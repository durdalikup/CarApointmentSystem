using CarApointmentSystem.Classes.Appointmemt_Procedures;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using CarApointmentSystem.Classes.Appointmemt_Procedures;

namespace CarApointmentSystem.Classes
{
    public class Appointment
    {
        // Randevu bilgilerinin barınacağı ve Randevu oluşturma gibi fonksiyonların bulunacağı sınıf

        public Car AppointmentCar { get; set; }
        public List<Maintenance> AppointmentMaintenance { get; set; } = new List<Maintenance>();
        public DateTime Appointmentdate { get; set; }
        
        public AppointmentStatus Status { get; set; }
        public Appointment(DateTime date) 
        {
            this.Appointmentdate = date;
            
        }


        public override string ToString()
        {
            return Appointmentdate.ToString("dd.MM.yyyy")+ " - " + AppointmentCar.Plate;
        }


    }
}
