using CarApointmentSystem.Classes;
using CarApointmentSystem.Classes.Appointmemt_Procedures;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarApointmentSystem
{
    public partial class Form3 : Form
    {


        private string _username;
        private Form1 loginform;

        CarApointmentSystem.Classes.Technician currentTechnician;




        public Form3(string username, Form1 loginform)
        {
            InitializeComponent();

            ///////////////////////////////////////////
            _username=username;



            currentTechnician = CarApointmentSystem.Classes.ListsRepo.AllTecnicians.FirstOrDefault(p => p.UserName == _username);
            //////////////////////////////////////////

            LoadTechnicianProfile();
            LoadDashboard();
        }


        private void LoadAppointmentsByDate(DateTime selecteddate)
        {
            listBox2.Items.Clear();

            foreach (var appt in CarApointmentSystem.Classes.ListsRepo.AllAppointments)
            {
                if (appt.Appointmentdate.Date == selecteddate.Date)
                {
                    listBox2.Items.Add(appt);
                }

            }


        }
        private void LoadDashboard()
        {
            listBox5.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();

            foreach (var appt in CarApointmentSystem.Classes.ListsRepo.AllAppointments)
            {
                listBox5.Items.Add(appt);

                if (appt.Status == AppointmentStatus.InProgress)
                {
                    listBox3.Items.Add(appt);
                }
                else if (appt.Status == AppointmentStatus.Done)
                {
                    listBox4.Items.Add(appt);
                }


            }
        }

        private void LoadTechnicianProfile()
        {
            label4.Text = currentTechnician.Name;
            label5.Text = currentTechnician.Surname;
            label6.Text = currentTechnician.UserName;

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 Loginscreen = new Form1();
            Loginscreen.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();


            foreach (var appt in CarApointmentSystem.Classes.ListsRepo.AllAppointments)
            {
                listBox1.Items.Add(appt);
            }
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
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel6.Visible = true;
            panel4.Visible = false;
            panel5.Visible = false;
            panel3.Visible = false;

        }

        private void button7_Click(object sender, EventArgs e)
        {
            LoadAppointmentsByDate(dateTimePicker1.Value);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            var appt = listBox2.SelectedItem as Appointment;
            if (appt == null)
                return;

            appt.Status = AppointmentStatus.InProgress;

            MessageBox.Show("The appointment is selected as In Progress.");
            LoadAppointmentsByDate(dateTimePicker1.Value);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            var appt = listBox2.SelectedItem as Appointment;
            if (appt == null) return;

            appt.Status = AppointmentStatus.Done;

            MessageBox.Show("The appointment is selected as Done.");
            LoadAppointmentsByDate(dateTimePicker1.Value);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            listBox5.Items.Clear();
            listBox3.Items.Clear();
            listBox4.Items.Clear();

            foreach (var appt in CarApointmentSystem.Classes.ListsRepo.AllAppointments)
            {
                listBox5.Items.Add(appt);

                if(appt.Status == AppointmentStatus.InProgress)
                {
                    listBox3.Items.Add(appt);
                }
                else if(appt.Status ==AppointmentStatus.Done)
                {
                    listBox4.Items.Add(appt);
                }


            }

            

        }
    }
}
