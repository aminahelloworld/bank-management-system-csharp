using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement2
{
    public class Customer : Person
    {
        private string plan;
        private double balance;
        private double savings;
        private string accountNumber;
        private string customerID;


        public string Plan
        {
            set { plan = value; }
            get { return plan; }
        }

        public double Balance
        {
            set { balance = value; }
            get { return balance; }
        }

        public double Savings
        {
            set { savings = value; }
            get { return savings; }
        }

        public string AccountNumber
        {
            set { accountNumber = value; }
            get { return accountNumber; }
        }

        public string CustomerID
        {
            set { customerID = value; }
            get { return customerID; }
        }
    }
}
