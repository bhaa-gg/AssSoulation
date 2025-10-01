using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssSoulation
{
    internal struct Person
    {
        
        public int Age { get; set; }
        public string Name { get; set; }
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public override string ToString() // here we override because we update the inherited method body
        {
            return $"Name: {Name}, Age: {Age}";
        }
    }
}
