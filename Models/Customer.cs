using System;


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