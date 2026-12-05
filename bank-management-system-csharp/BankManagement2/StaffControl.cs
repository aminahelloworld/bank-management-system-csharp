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
    public partial class StaffControl : Form
    {
        public StaffControl()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void StaffControl_Load(object sender, EventArgs e)
        {
            textBox2.Text = "0";
            textBox3.Text = "0";
            textBox4.Text = "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int unpayedhours = Convert.ToInt32(textBox2.Text);

                int extrahours = Convert.ToInt32(textBox3.Text);

                double total = (unpayedhours * 100) + (extrahours * 140);

                textBox4.Text = total.ToString();

                MessageBox.Show("Salary is Paid!");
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
                int normalhours = Convert.ToInt32(textBox5.Text);
                int extrahour = Convert.ToInt32(textBox6.Text);

                textBox2.Text = normalhours.ToString();
                textBox3.Text = extrahour.ToString();

                MessageBox.Show("Hours added!");
            }
            catch
            {
                MessageBox.Show("Wrong Data!");
            }
        }
    }
}
