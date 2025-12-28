using CarApointmentSystem.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CarApointmentSystem
{
    public partial class Form2 : Form
    {
        private string _username;
        private Form1 _loginform;

        private CarApointmentSystem.Classes.Customer currentcusstomer;

        public Form2(string username, Form1 loginform)
        {

            InitializeComponent();

            ///////////////////////////////////////////////////////////////
            _loginform = loginform;
            _username = username;
            /////////////////////////////////////////////////////////////
            
            checkedListBox1.Items.Clear();

            foreach(var m in MaintenanceCataloge.MaintenancesItems)
            {
                checkedListBox1.Items.Add(m);
            }

            ////////////////////////////////////////////////////////////
            label1.Text = username;
            currentcusstomer = CarApointmentSystem.Classes.ListsRepo.AllCustomers.FirstOrDefault(p => p.UserName == _username);

            if (currentcusstomer == null)
            {
                MessageBox.Show("User not found");
                Close();
            }
            ///////////////////////////////////////////////////////////

            LoadCustomerAppointments();
            LoadCustomer();
            LoadCustomersCar();
        }




        private void LoadCustomerAppointment() 
        {
            listBox1.Items.Clear();

            if(currentcusstomer.CustomerAppointments!=null)
            {
                foreach(var apoint in currentcusstomer.CustomerAppointments)
                {
                  
                    listBox1.Items.Add(apoint);

                }
            }
        }

        private void LoadCustomerAppointments()
        {
            listBox1.Items.Clear();
            if(currentcusstomer.CustomerAppointments != null)
            {
                foreach(var apt in currentcusstomer.CustomerAppointments)
                {
                    listBox1.Items.Add(apt);
                }
            }
        }


        private void LoadCustomersCar()
        {
            listBox3.Items.Clear();
            listBox2.Items.Clear();
            checkedListBox2.Items.Clear();
            

            if (currentcusstomer.CustomersCar != null)
            {
                foreach (var car in currentcusstomer.CustomersCar)
                {
                    listBox2.Items.Add(car);
                    listBox3.Items.Add(car);
                    checkedListBox2.Items.Add(car);
                }
            }
        }
        private void LoadCustomer()
        {
            if (currentcusstomer == null) return;

            if (currentcusstomer.Name != null)
                label8.Text = currentcusstomer.Name;
            else
                label8.Text = "";

            if (currentcusstomer.Surname != null)
                label9.Text = currentcusstomer.Surname;
            else
                label9.Text = "";

            if (currentcusstomer.Phone != null)
                label10.Text = currentcusstomer.Phone;
            else
                label10.Text = "";

            if (currentcusstomer.Email != null)
                label11.Text = currentcusstomer.Email;
            else
                label11.Text = "";

            if (currentcusstomer.Gender != null)
                label12.Text = currentcusstomer.Gender;
            else
                label12.Text = "";


            if (currentcusstomer.Address != null)
                label13.Text = currentcusstomer.Address.Wholeaddress;
            else
                label13.Text = "";

            if (currentcusstomer.Name != null)
                label25.Text = currentcusstomer.Name;
            else
                label25.Text = "";



        }

        private void button5_Click(object sender, EventArgs e)
        {

            _loginform.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;
            panel4.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel4.Visible = true;
            panel3.Visible = false;
            panel5.Visible = false;
            panel6.Visible = false;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            


            panel5.Visible = true;
            panel6.Visible = false;
            panel4.Visible = false;
            panel3.Visible = false;

            LoadCustomersCar();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel6.Visible = true;
            panel5.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel7.Visible = true;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            panel7.Visible = false;

            CarApointmentSystem.Classes.Address entityaddress = new CarApointmentSystem.Classes.Address
            {
                Street = textBox6.Text,
                District = textBox7.Text,
                City = textBox8.Text,
                Postalcode = textBox9.Text,
                Wholeaddress = textBox6.Text + " Street, " + textBox7.Text + ", " + textBox8.Text + ", " + textBox9.Text,

            };

            currentcusstomer.UserInfoUpdate(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text, textBox5.Text, entityaddress);


            currentcusstomer.Address = entityaddress;

            LoadCustomer();

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();

        }


        private void button9_Click(object sender, EventArgs e)
        {

            

            string searchingplate = textBox14.Text.ToUpper();

            var existingcar = CarApointmentSystem.Classes.ListsRepo.AllCars.FirstOrDefault(p => p.Plate == searchingplate);

            if (existingcar != null)
            {
                MessageBox.Show("This license plate is already in use. Please check the information you entered.");

                textBox14.Clear();
            }
            else
            {

                try
                {



                    CarApointmentSystem.Classes.Car entitycar = new CarApointmentSystem.Classes.Car(
                        textBox10.Text,
                        textBox11.Text,
                        textBox12.Text,
                        textBox13.Text,
                        textBox14.Text

                        );

                    if (currentcusstomer.CustomersCar == null)
                    {
                        currentcusstomer.CustomersCar = new List<CarApointmentSystem.Classes.Car>();
                    }

                    
                    currentcusstomer.CustomersCar.Add(entitycar);
                    CarApointmentSystem.Classes.ListsRepo.AllCars.Add(entitycar);

                    LoadCustomersCar();

                    textBox10.Clear();
                    textBox11.Clear();
                    textBox12.Clear();
                    textBox13.Clear();
                    textBox14.Clear();


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                    textBox10.Clear();
                    textBox11.Clear();
                    textBox12.Clear();
                    textBox13.Clear();
                    textBox14.Clear();
                }
            }



        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItems == null)
                return;

            CarApointmentSystem.Classes.Car selectedcar = (Car)listBox2.SelectedItem;
            
            
            currentcusstomer.CustomersCar.Remove(selectedcar);
            CarApointmentSystem.Classes.ListsRepo.AllCars.Remove(selectedcar);


            LoadCustomersCar();
        }

        private void button8_Click(object sender, EventArgs e)
        { 


            if(currentcusstomer.CustomersCar == null)
            {
                MessageBox.Show("You can't create a appointment if you didn't add any vehicle");
            }
            else
            {
                if (currentcusstomer.CustomerAppointments == null)
                {
                    currentcusstomer.CustomerAppointments = new List<CarApointmentSystem.Classes.Appointment>();
                }

                for (int i = 0; i < checkedListBox2.CheckedItems.Count; i++)
                {
                    Car selectedcar=(Car)checkedListBox2.CheckedItems[i];

                    CarApointmentSystem.Classes.Appointment entityappointment = new CarApointmentSystem.Classes.Appointment(DateTime.Parse(dateTimePicker1.Text));

                    entityappointment.AppointmentCar = selectedcar;

                    
                    currentcusstomer.CustomerAppointments.Add(entityappointment);
                    CarApointmentSystem.Classes.ListsRepo.AllAppointments.Add(entityappointment);

                    MessageBox.Show("Your Appointment was confirmed");
                    entityappointment.Status=CarApointmentSystem.Classes.Appointmemt_Procedures.AppointmentStatus.Planned;
                }

                
            }



            LoadCustomerAppointment();

        }
    }
}
