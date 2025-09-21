using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManger.Models
{
    public class Address :ContactDetail
    {
        public string Place { get; set; } = " ";

        public Address() { } //default constructor

        public Address(string place,string type="Home", string description="") :base (type , description) //calling base class constructor
        {
            
            Place = place ?? string.Empty; // this keyword to differentiate between property and parameter
        }


        public override string GetFullDetails() //overriding abstract method
        {
            return $"Address [{Type}] {Place} - {Description}";
        }

        
    }
}
