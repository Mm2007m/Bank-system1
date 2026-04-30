using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_system
{
    class Person
    {
        public string Name { get; set; }
        public string NationalID { get; set; }

        public Person(string name, string nationalID)
        {
            Name = name;
            NationalID = nationalID;
        }

        public Person()
        {

        }
    }
}

