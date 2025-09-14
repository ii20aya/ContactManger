using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManger.Models
{
    public class Phone: ContactDetail
    {
        public string num { get; set; } = "";

        public Phone() { } //default constructor
        public Phone(string type, string description, string number) : base(type, description) //calling base class constructor
            {
            Type = type;
            Description = description;
            num = number; // this keyword to differentiate between property and parameter
        }

        public override string GetFullDetails() //overriding abstract method
        {
            return $"Phone Number: {num}, Type: {Type}, Description: {Description}";
        }
    }
}
