using CarApointmentSystem.Classes;

namespace CarApointmentSystem
{
    public partial class Form1 : Form
    {
        CarApointmentSystem.Classes.Customer entitycustomer;

        private Panel animatingPanel;
        private int goalpanel;
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {


            animatingPanel = panel1;
            goalpanel = 820;
            timer2.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            animatingPanel.Width = animatingPanel.Width - 20;
            if (animatingPanel.Width <= goalpanel)
            {

                timer1.Stop();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            animatingPanel = panel2;
            goalpanel = 400;
            timer1.Start();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            animatingPanel.Width = animatingPanel.Width + 20;
            if (animatingPanel.Width >= goalpanel)
            {

                timer2.Stop();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            animatingPanel = panel1;
            goalpanel = 200;
            timer1.Start();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            animatingPanel = panel2;
            goalpanel = 1000;
            timer2.Start();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Manager")
            {
                if (textBox5.Text == Manager.admin.UserName && textBox4.Text == Manager.admin.Password)
                {
                    Form4 Managerscreen = new Form4();
                    Managerscreen.Show();
                    this.Hide();

                    textBox4.Clear();
                    textBox5.Clear();

                }
                else
                {
                    MessageBox.Show("Wrong username or password");
                }
            }
            else if (comboBox1.Text == "Technician")
            {
                var logintechnicain = CarApointmentSystem.Classes.ListsRepo.AllTecnicians.FirstOrDefault
                    (p => p.UserName == textBox5.Text && p.Password == textBox4.Text);


                if (logintechnicain != null)
                {

                    Form3 Tecnicianscreen = new Form3(logintechnicain.UserName, this);
                    Tecnicianscreen.Show();
                    this.Hide();

                    textBox4.Clear();
                    textBox5.Clear();


                }
                else
                {
                    MessageBox.Show("Wrong username or password");
                }

            }
            else if (comboBox1.Text == "Customer")
            {
                CarApointmentSystem.Classes.Customer logincustomer = CarApointmentSystem.Classes.ListsRepo.AllCustomers.FirstOrDefault
                    (p => p.UserName == textBox5.Text && p.Password == textBox4.Text);


                if(logincustomer != null)
                {
                    
                    Form2 Customerscreen = new Form2(logincustomer.UserName,this);
                    Customerscreen.Show();
                    this.Hide();

                    textBox4.Clear();
                    textBox5.Clear();
                    

                }
                else
                {
                    MessageBox.Show("Wrong username or password");
                }
            }


        }

        public void button6_Click(object sender, EventArgs e)
        {
            string usernamecontrol=textBox1.Text;

            List<CarApointmentSystem.Classes.Customer> sameusername= 
                CarApointmentSystem.Classes.ListsRepo.AllCustomers.Where(p=>p.UserName== usernamecontrol).ToList();
            
            if (sameusername.Count > 0)
            {
                MessageBox.Show("The username is already taken.");
                
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
            else
            {
                if (textBox2.Text == textBox3.Text)
                {
                    CarApointmentSystem.Classes.Customer entitycustomer =
                    new CarApointmentSystem.Classes.Customer(textBox1.Text, textBox2.Text);

                    CarApointmentSystem.Classes.ListsRepo.AllCustomers.Add(entitycustomer);

                    MessageBox.Show("The registration is successful.");

                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                }
                else
                {
                    MessageBox.Show("The passwords you entered do not match.");
                    textBox2.Clear();
                    textBox3.Clear();
                }
            }

            

            
        }
    }
}
