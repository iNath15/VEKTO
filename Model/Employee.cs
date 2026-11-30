using System;
using System.Collections.Generic;
using System.Text;

namespace VEKTO.Model
{
    public class Employee
    {
        public string Name { get; private set; }

        public Employee(string name)
        {
            Name = name;
        }
    }
}
