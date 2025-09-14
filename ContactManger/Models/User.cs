using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManger.Models
{


    public enum Gender {None ,  Male, Female }
    public class User
    {
        private static int userId = 1; //encapsulated static field to generate unique id for each user
        public int Id { get; private set; } 
        public string firstName { get; set; } = "";
        public string lastName { get; set; } = "";
        public Gender Gender { get; set; } = Gender.None; //default value=0
        
        public DateTime adddate { get; private set; } // will declared at construction time and will not be changed

        //composition 
        //with phone , email , address
        public List<Phone> Phones { get; set; } = new List<Phone>();
        public List<Email> Emails { get; set; } = new List<Email>();
        public List<Address> Addresses { get; set; } = new List<Address>();

        public User() //default constructor
        {
            Id = userId++;
            adddate = DateTime.UtcNow;
        }

        //this constructor not handel compmosiotns attribute why?

        public User(string fname, string lname, Gender gender) : this() //parameterized constructor , this mean calling default constructor first then this constructor
        {
            firstName = fname;
            lastName = lname;
            Gender = gender;
           
        }

        public string showBasicInfo()
        {
            return $"ID: {Id}, Name: {firstName} {lastName} , phone count: {Phones.Count}, email count: {Emails.Count}, address count: {Addresses.Count}";


        }

        public bool matches(string a) { 
        a= a.ToLower();
            if (firstName.ToLower().Contains(a) || lastName.ToLower().Contains(a) || City.ToLower().Contains(a))
                return true;
            return false;
        }

    }
}
