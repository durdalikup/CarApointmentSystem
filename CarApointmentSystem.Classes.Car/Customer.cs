using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarApointmentSystem.Classes
{
    public class Customer : User
    {
        
 


 
        public List<CarApointmentSystem.Classes.Car> CustomersCar {  get; set; }
        public List<CarApointmentSystem.Classes.Appointment> CustomerAppointments { get; set; }
        
        

        public string Phone {  get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public Address Address { get; set; }

        public Customer(string user,string passw ) 
        {
            this.UserName = user;
            this.Password = passw;

            List<CarApointmentSystem.Classes.Car> Customerscar=new List<CarApointmentSystem.Classes.Car>();
            List<CarApointmentSystem.Classes.Appointment> CustomerAppointments= new List<CarApointmentSystem.Classes.Appointment>();
        }

        public void UserInfoUpdate(string name,string surname,string phonenumber,string email,string gender,Address address) 
        {
            Name=name.ToUpper();
            Surname=surname.ToUpper();
            Phone=phonenumber;
            Email=email;
            Gender=gender.ToUpper();
            Address=address;  
        }


    }
}
