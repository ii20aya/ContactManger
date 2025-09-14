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

        public Address(string type, string description, string place) :base (type , description) //calling base class constructor
        {
            Type = type;
            Description = description;
            Place = place; // this keyword to differentiate between property and parameter
        }


        public override string GetFullDetails() //overriding abstract method
        {
            return $"Address: {Place}, Type: {Type}, Description: {Description}";
        }

        public override string editDetails(string type, string description) //overriding virtual method
        {
            return $"Address [{Type}] {Place} - {Description}";
        }
    }
}
