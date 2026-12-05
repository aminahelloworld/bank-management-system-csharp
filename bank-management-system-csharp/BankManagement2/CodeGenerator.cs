using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement2
{
    internal class CodeGenerator
    {
        static Random r = new Random();

        public static string CreateCustomerID()
        {
            bool check = true;
            string new_id = "";
            while (check == true)
            {
                string letters = "ABCDE";
                new_id = letters[r.Next(0, letters.Length)].ToString()
                    + "-"
                    + r.Next(1000, 9999).ToString();
                check = false;
                for (int i = 0; i < BankData.customers.Count; i++)
                {
                    if (BankData.customers[i].CustomerID == new_id)
                    {
                        check = true;
                    }
                }
            }
            return new_id;
        }

        public static string CreateStaffID()
        {
            bool check = true;
            string new_id = "";
            while (check == true)
            {
                string letters = "TLXYZ";

                new_id = letters[r.Next(0, letters.Length)].ToString()
                    + "-"
                    + r.Next(1000, 9999).ToString();

                check = false;

                for (int i = 0; i < BankData.staffs.Count; i++)
                {
                    if (BankData.staffs[i].StaffID == new_id)
                    {
                        check = true;
                    }
                }
            }
            return new_id;
        }
        public static string CreateAccountNumber()
        {
            bool check = true;

            string new_account = "";

            while (check == true)
            {
                new_account = "5585"
                    + " "
                    + r.Next(1000, 9999).ToString()
                    + " "
                    + r.Next(1000, 9999).ToString()
                    + " "
                    + r.Next(1000, 9999).ToString();

                check = false;

                for (int i = 0; i < BankData.customers.Count; i++)
                {
                    if (BankData.customers[i].AccountNumber == new_account)
                    {
                        check = true;
                    }
                }
            }
            return new_account;
        }
    }
}
