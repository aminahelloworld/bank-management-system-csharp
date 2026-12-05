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
    public partial class AddCustomer : Form
    {
        string Ppath = "";

        public AddCustomer()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddCustomer_Load(object sender, EventArgs e)
        {
            textBox7.Text = CodeGenerator.CreateAccountNumber();
            textBox8.Text = CodeGenerator.CreateCustomerID();

            textBox7.ReadOnly = true;
            textBox8.ReadOnly = true;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Customer c = new Customer();
            try
            {
                c.Name = textBox1.Text;
                c.LastName = textBox2.Text;
                c.Contact = textBox3.Text;
                c.Email = textBox4.Text;
                c.Address = textBox5.Text;
                c.Balance = Convert.ToDouble(textBox6.Text);
                c.Plan = comboBox1.Text;
                c.AccountNumber = textBox7.Text;
                c.CustomerID = textBox8.Text;
                c.Photo = Ppath;

                FileStream fs = new FileStream("Customer.txt",
                                FileMode.Append,
                                FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                sw.WriteLine(c.Name + "*" +
                             c.LastName + "*" +
                             c.Contact + "*" +
                             c.Email + "*" +
                             c.Address + "*" +
                             c.Plan + "*" +
                             c.Balance + "*" +
                             c.AccountNumber + "*" +
                             c.CustomerID + "*" +
                             c.Photo);

                sw.Close();
                fs.Close();

                MessageBox.Show("Customer Added!");

                textBox7.Text = CodeGenerator.CreateAccountNumber();
                textBox8.Text = CodeGenerator.CreateCustomerID();

                c.Photo = Ppath;

            }
            catch
            {
                MessageBox.Show("Wrong Data!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();

            Ppath = openFileDialog1.FileName;

            pictureBox1.Image = Image.FromFile(Ppath);
        }
    }
}
