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
    public partial class ShowCustomer : Form
    {
        List<Customer> list = new List<Customer>();
        int i = 0;
        public ShowCustomer()
        {
            InitializeComponent();
        }

        public void ShowData()
        {
            textBox1.Text = list[i].Name;
            textBox2.Text = list[i].LastName;
            textBox3.Text = list[i].Email;
            textBox4.Text = list[i].Contact;
            textBox5.Text = list[i].Address;
            textBox6.Text = list[i].AccountNumber;
            textBox7.Text = list[i].CustomerID;
            textBox8.Text = list[i].Plan;
            textBox9.Text = list[i].Balance.ToString();

            try
            {
                pictureBox1.Image = Image.FromFile(list[i].Photo);
            }
            catch
            {
                pictureBox1.Image = null;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowCustomer_Load(object sender, EventArgs e)
        {
            FileStream fs = new FileStream("Customer.txt",
                                FileMode.Open,
                                FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            while (!sr.EndOfStream)
            {
                Customer c = new Customer();

                string s = sr.ReadLine();
                string[] word = s.Split('*');

                c.Name = word[0];
                c.LastName = word[1];
                c.Contact = word[2];
                c.Email = word[3];
                c.Address = word[4];
                c.Plan = word[5];
                c.Balance = Convert.ToDouble(word[6]);
                c.AccountNumber = word[7];
                c.CustomerID = word[8];
                c.Photo = word[9];

                list.Add(c);
            }
            sr.Close();
            fs.Close();

            if (list.Count > 0)
            {
                ShowData();
            }
            else
            {
                MessageBox.Show("No Customer");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AccountControl sc = new AccountControl();
            sc.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (i < list.Count - 1)
            {
                i++;
                ShowData();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {
                i--;
                ShowData();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EditCustomer ec = new EditCustomer();
            ec.ShowDialog();

        }
    }
}
