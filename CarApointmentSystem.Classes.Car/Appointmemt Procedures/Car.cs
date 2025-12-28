using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace CarApointmentSystem.Classes
{
    public class Car
    {
        // Araç bilgilerinin barınacağı ve araç hakkındaki güncelleme vb fonksiyonların bulunacağı sınıf
        private string plate;
        private string brand;
        private string model;
        private string year;





        public string Color { get; set; }
        public string Model
        {
            get { return model; }

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("The model info can not be empty");

                model = value;
            }

        }


        public string Brand
        {
            get { return brand; }

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("The brand info can not be empty");

                brand = value;
            }

        }
       
        public string Year
        {
            get { return year; }

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("The year  info can not be empty");

                year = value;
            }

        }
        public string Plate 
        { 
            get { return plate; }

            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ArgumentException("The plate info can not be empty");

                plate = value;
            }
                
        }




        public Car(string brand, string model, string color, string year, string plate) 
        {
            Model = model.ToUpper();
            Brand = brand.ToUpper();
            Color = color.ToUpper();
            Year = year.ToUpper();
            Plate = plate.ToUpper();
        }

        public override string ToString()
        {
            return Brand+"-"+Model+"-"+Color + "-" +Year + "-" +Plate;
        }
    }
}
