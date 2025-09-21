using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace ContactManger.Models
{
    public class Email : ContactDetail
    {
        public string emailaddress { get; set; } = "";

        public Email() { } //default constructor
        public Email( string email, string type="Personal", string description="") : base(type, description) //calling base class constructor


            {
          
            emailaddress = email ?? string.Empty; // this keyword to differentiate between property and parameter
        }

        public override string GetFullDetails() //overriding abstract method
        {
            return $"Email [{Type}] {emailaddress} - {Description}";
        }

    }
}
