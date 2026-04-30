using Bank_system_1;
using Bank_system1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Bank_system
{
    class Customer : Person
    {
        public int CustomerID { get; set; }

        public Customer(int id, string name, string nationalID)
            : base(name, nationalID)
        {
            CustomerID = id;
        }
        public Customer()
        {

        }
        public void DisplayCustomer()
        {
            Console.WriteLine("Customer ID: " + CustomerID);
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("National ID: " + NationalID);
        }
    }
}