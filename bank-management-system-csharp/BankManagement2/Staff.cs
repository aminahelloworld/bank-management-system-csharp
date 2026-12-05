using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement2
{
    public class Staff : Person
    {
        private string role;
        private double staffBalance;
        private int normalHours;
        private int extraHours;
        private double salaryPerHour;
        private string staffID;

        public string Role
        {
            set { role = value; }
            get { return role; }
        }

        public double StaffBalance
        {
            set { staffBalance = value; }
            get { return staffBalance; }
        }

        public int NormalHours
        {
            set { normalHours = value; }
            get { return normalHours; }
        }

        public int ExtraHours
        {
            set { extraHours = value; }
            get { return extraHours; }
        }

        public double SalaryPerHour
        {
            set { salaryPerHour = value; }
            get { return salaryPerHour; }
        }
        public string StaffID
        {
            set { staffID = value; }
            get { return staffID; }
        }
    }
}
