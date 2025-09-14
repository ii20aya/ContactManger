using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManger.Models
{
    public class Email : ContactDetail
    {
        public string emailaddress { get; set; } = "";

        public Email() { } //default constructor
        public Email(string type, string description, string email) : base(type, description) //calling base class constructor
            {
            Type = type;
            Description = description;
            emailaddress = email; // this keyword to differentiate between property and parameter
        }

        public override string GetFullDetails() //overriding abstract method
        {
            return $"Email Address: {emailaddress}, Type: {Type}, Description: {Description}";
        }

    }
}
