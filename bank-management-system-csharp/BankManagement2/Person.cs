using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagement2
{
    public abstract class Person
    {
        private string name;
        private string lastName;
        private string contact;
        private string email;
        private string address;
        private string photo;

        public string Name
        {
            set { name = value; }
            get { return name; }
        }

        public string LastName
        {
            set { lastName = value; }
            get { return lastName; }
        }

        public string Contact
        {
            set { contact = value; }
            get { return contact; }
        }

        public string Email
        {
            set { email = value; }
            get { return email; }
        }

        public string Address
        {
            set { address = value; }
            get { return address; }
        }

        public string Photo
        {
            set { photo = value; }
            get { return photo; }
        }
    }
}
