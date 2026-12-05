using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagement2
{
    public partial class AddStaff : Form
    {
        string Ppath = "";
        public AddStaff()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddStaff_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();

            Ppath = openFileDialog1.FileName;

            pictureBox1.Image = Image.FromFile(Ppath);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Staff s = new Staff();
            try
            {
                s.StaffID = textBox1.Text;
                s.Name = textBox2.Text;
                s.LastName = textBox3.Text;
                s.Contact = textBox4.Text;
                s.Email = textBox5.Text;
                s.Address = textBox6.Text;
                s.Role = comboBox1.Text;
                s.Photo = Ppath;

                s.NormalHours = 0;
                s.ExtraHours = 0;
                s.StaffBalance = 0;

                if (s.Role == "General Manager")
                {
                    s.SalaryPerHour = 100;
                }
                else if (s.Role == "Service Operator")
                {
                    s.SalaryPerHour = 70;
                }
                else if (s.Role == "Call Center")
                {
                    s.SalaryPerHour = 60;
                }
                else
                {
                    s.SalaryPerHour = 50;
                }

                FileStream fs = new FileStream("Staff.txt",
                                               FileMode.Append,
                                               FileAccess.Write);

                StreamWriter sw = new StreamWriter(fs);

                sw.WriteLine(s.StaffID + "* " +
                       s.Name + "*" +
                       s.LastName + "*" +
                       s.Contact + "*" +
                       s.Email + "*" +
                       s.Address + "*" +
                       s.Role + "*" +
                       s.NormalHours + "*" +
                       s.ExtraHours + "*" +
                       s.SalaryPerHour + "*" +
                       s.StaffBalance + "*" +
                       s.Photo);


                sw.Close();
                fs.Close();

                MessageBox.Show("Staff Added!");

                textBox1.Text = CodeGenerator.CreateStaffID();

            }
            catch
            {
                MessageBox.Show("Wrong Data!");
            }
        }
    }
}
