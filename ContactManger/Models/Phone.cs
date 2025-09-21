using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ContactManger.Models
{
    public class Phone: ContactDetail
    {
        public string num { get; set; } = "";

        public Phone() { } //default constructor
        public Phone( string number, string type ="Mobile", string description ="") : base(type, description ) //calling base class constructor
            {
           
            num = number ?? string.Empty; // this keyword to differentiate between property and parameter
        }

        public override string GetFullDetails() //overriding abstract method
        {
            return $"Phone [{Type}] {num} - {Description}";
        }
    }
}
