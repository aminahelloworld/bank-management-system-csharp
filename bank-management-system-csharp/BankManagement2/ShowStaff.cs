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
    public partial class ShowStaff : Form
    {
        List<Staff> list = new List<Staff>();
        int j = 0;
        public ShowStaff()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public void ShowStaffData()
        {
            textBox1.Text = list[j].StaffID;
            textBox2.Text = list[j].Name;
            textBox3.Text = list[j].LastName;
            textBox4.Text = list[j].Contact;
            textBox5.Text = list[j].Email;
            textBox6.Text = list[j].Address;

            textBox7.Text = list[j].Role;
            textBox8.Text = list[j].NormalHours.ToString();
            textBox9.Text = list[j].ExtraHours.ToString();
            textBox10.Text = list[j].SalaryPerHour.ToString();
            textBox11.Text = list[j].StaffBalance.ToString();

            try
            {
                pictureBox1.Image = Image.FromFile(list[j].Photo);
            }
            catch
            {
                pictureBox1.Image = null;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            StaffControl sc = new StaffControl();
            sc.ShowDialog();
        }

        private void ShowStaff_Load(object sender, EventArgs e)
        {
            FileStream fs = new FileStream("Staff.txt",
                                FileMode.Open,
                                FileAccess.Read);
            StreamReader sr = new StreamReader(fs);

            while (!sr.EndOfStream)
            {
                string s = sr.ReadLine();
                if (s != "")
                {
                    string[] word = s.Split('*');

                    Staff st = new Staff();

                    st.StaffID = word[0];
                    st.Name = word[1];
                    st.LastName = word[2];
                    st.Email = word[3];
                    st.Contact = word[4];
                    st.Address = word[5];
                    st.Role = word[6];
                    st.NormalHours = Convert.ToInt32(word[7]);
                    st.ExtraHours = Convert.ToInt32(word[8]);
                    st.SalaryPerHour = Convert.ToDouble(word[9]);
                    st.StaffBalance = Convert.ToDouble(word[10]);
                    st.Photo = word[11];

                    list.Add(st);
                }
            }
            sr.Close();
            fs.Close();

            if (list.Count > 0)
            {
                ShowStaffData();
            }
            else
            {
                MessageBox.Show("No Staff");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (j < list.Count - 1)
            {
                j++;
                ShowStaffData();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (j > 0)
            {
                j--;
                ShowStaffData();
            }
        }
    }
}
