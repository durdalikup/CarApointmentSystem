using CarApointmentSystem.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarApointmentSystem
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();

            /////////////////////////////////////

            LoadMaintenances();
            LoadTEchnicianList();
            LoadAllAppointments();
        }


        private void LoadAllAppointments()
        {
            listBox5.Items.Clear();

            foreach (var apt in CarApointmentSystem.Classes.ListsRepo.AllAppointments)
            {
                listBox5.Items.Add(apt);
            }

        }


        private void LoadMaintenances()
        {
            listBox1.Items.Clear();
            listBox3.Items.Clear();

            foreach (var item in MaintenanceCataloge.MaintenancesItems)
            {
                listBox1.Items.Add(item);
                listBox3.Items.Add(item);
            }


        }
        private void LoadTEchnicianList()
        {
            listBox2.Items.Clear();
            listBox4.Items.Clear();

            foreach (var tech in CarApointmentSystem.Classes.ListsRepo.AllTecnicians)
            {
                listBox2.Items.Add(tech);
                listBox4.Items.Add(tech);
            }


        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 Loginscreen = new Form1();
            Loginscreen.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel3.Visible = true;
            panel4.Visible = false;
            panel5.Visible = false;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
            panel4.Visible = true;
            panel5.Visible = false;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
            panel4.Visible = false;
            panel5.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == null || textBox2.Text == null)
            {
                MessageBox.Show("All necessary information must be entered completely.");
                return;
            }
            else
            {
                CarApointmentSystem.Classes.Maintenance maintenance = new
                   CarApointmentSystem.Classes.Maintenance(textBox1.Text, int.Parse(textBox2.Text));

                CarApointmentSystem.Classes.MaintenanceCataloge.MaintenancesItems.Add(maintenance);

                MessageBox.Show("The Maintenance has been added to Maintenance List.");
            }



        }

        private void button6_Click(object sender, EventArgs e)
        {
            var selectedmaintenance = listBox1.SelectedItem as Maintenance;

            if (selectedmaintenance != null)
            {
                MaintenanceCataloge.MaintenancesItems.Remove(selectedmaintenance);

                LoadMaintenances();

                MessageBox.Show("The selected maintenance has been deleted.");
            }
            else
            {
                MessageBox.Show("If you want to delete maintenance, you must select it from the list.");
            }



        }

        private void button7_Click(object sender, EventArgs e)
        {
            CarApointmentSystem.Classes.Technician technician =
                new CarApointmentSystem.Classes.Technician(textBox3.Text, textBox4.Text, textBox5.Text, textBox6.Text);


            CarApointmentSystem.Classes.ListsRepo.AllTecnicians.Add(technician);

            MessageBox.Show("The Tecnician hac been added successfully.");

            LoadTEchnicianList();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            var selectedtech = listBox2.SelectedItem as Technician;

            if (selectedtech != null)
            {
                CarApointmentSystem.Classes.ListsRepo.AllTecnicians.Remove(selectedtech);

                MessageBox.Show("Selected Technician has been removed from Technician List.");

                LoadTEchnicianList();

            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            LoadMaintenances();
            LoadTEchnicianList();
            LoadAllAppointments();
        }
    }
}
