using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManger.Models
{
    public  abstract class ContactDetail
    {
        //this will be an abstract class for --> email , phone , address
        // type , descreption is common for all 

        public int Id { get; set; }
        public string Type { get; set; } = "other";
        public string Description { get; set; } = " ";


        protected  ContactDetail() { } //default constructor
        protected ContactDetail( string type , string description) //parameterized constructor
        {
            Type = type?? "other";
            Description = description ?? string.Empty; // to avoid null reference exception
        }

        public abstract string GetFullDetails(); //abstract method implementation in derived classes

        //public virtual string editDetails(string type , string description) //virtual method can be overridden in derived classes
        //{
        //    Type = type;
        //    Description = description;
        //    return "Details updated successfully";

        //}




    }
}
