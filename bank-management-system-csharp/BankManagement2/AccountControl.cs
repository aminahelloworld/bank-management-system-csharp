using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankManagement2
{
    public partial class AccountControl : Form
    {
        public AccountControl()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double balance = Convert.ToDouble(textBox3.Text);
                double withdraw = Convert.ToDouble(textBox5.Text);
                if (withdraw > balance)
                {
                    MessageBox.Show("Not Enough Money!");
                }
                else
                {
                    balance = balance - withdraw;
                    textBox3.Text = balance.ToString();
                    MessageBox.Show("Money is Withdrawn");
                }
            }
            catch
            {
                MessageBox.Show("Wrong Data!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                double balance = Convert.ToDouble(textBox3.Text);
                double saving = Convert.ToDouble(textBox4.Text);
                double move = Convert.ToDouble(textBox6.Text);
                if (move > balance)
                {
                    MessageBox.Show("Not Enough Money!");
                }
                else
                {
                    balance = balance - move;
                    saving = saving + move;
                    textBox3.Text = balance.ToString();
                    textBox4.Text = saving.ToString();
                    MessageBox.Show("Money is Moved");
                }
            }
            catch
            {
                MessageBox.Show("Wrong Data!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                double balance = Convert.ToDouble(textBox3.Text);
                double deposit = Convert.ToDouble(textBox7.Text);

                balance = balance + deposit;
                textBox3.Text = balance.ToString();
                MessageBox.Show("Money Deposited!");
            }
            catch
            {
                MessageBox.Show("Wrong Data!");
            }
        }
    }
}
