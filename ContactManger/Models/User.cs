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
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public Gender Gender { get; set; } = Gender.None; //default value=0
        
        public DateTime adddate { get; private set; } // will declared at construction time and will not be changed

        //composition 
        //with phone , email , address
        // Use private lists and expose read-only views to prevent external replacement
        private readonly List<Address> _addresses = new List<Address>();
        private readonly List<Phone> _phones = new List<Phone>();
        private readonly List<Email> _emails = new List<Email>();


        public IReadOnlyList<Address> Addresses => _addresses.AsReadOnly();
        public IReadOnlyList<Phone> Phones => _phones.AsReadOnly();
        public IReadOnlyList<Email> Emails => _emails.AsReadOnly();

        public User() //default constructor
        {
            Id = userId++;
            adddate = DateTime.UtcNow;
        }

        //this constructor not handel compmosiotns attribute why?
        //Phones , Emails , addresses?


        //public User(string fname, string lname, Gender gender) : this() //parameterized constructor , this mean calling default constructor first then this constructor
        //{
        //    firstName = fname;
        //    lastName = lname;
        //    Gender = gender;
        //    //Id and adddate will be initialized from default constructor


        //}


        //paramtrized constructor handel firstname . lastname , gender , Phines , Emails , Addresses
        public User(string firstName, string lastName, Gender gender,
                  IEnumerable<Phone>? phones = null,
                  IEnumerable<Email>? emails = null,
                  IEnumerable<Address>? addresses = null) : this()
        {
            
            FirstName = firstName ?? string.Empty;
            LastName = lastName ?? string.Empty;
            Gender = gender;
           

            if (phones != null)
                foreach (var p in phones) AddPhone(p);

            if (emails != null)
                foreach (var e in emails) AddEmail(e);

            if (addresses != null)
                foreach (var a in addresses) AddAddress(a);
        }




        // Controlled mutation methods (encapsulation)
        public void AddAddress(Address a)
        {
            if (a == null) throw new ArgumentNullException(nameof(a));
            if (!_addresses.Any(x => x.GetFullDetails() == a.GetFullDetails()))
                _addresses.Add(a);
        }

        public void RemoveAddress(int indexOrId)
        {
            var item = _addresses.FirstOrDefault(a => a.Id == indexOrId) ?? (_addresses.ElementAtOrDefault(indexOrId));
            if (item != null) _addresses.Remove(item);
        }

        public void AddPhone(Phone p)
        {
            if (p == null) throw new ArgumentNullException(nameof(p));
            if (!_phones.Any(x => x.num == p.num))
                _phones.Add(p);
        }

        public void RemovePhone(int indexOrId)
        {
            var item = _phones.FirstOrDefault(p => p.Id == indexOrId) ?? (_phones.ElementAtOrDefault(indexOrId));
            if (item != null) _phones.Remove(item);
        }

        public void AddEmail(Email e)
        {
            if (e == null) throw new ArgumentNullException(nameof(e));
            if (!_emails.Any(x => x.emailaddress == e.emailaddress))
                _emails.Add(e);
        }

        public void RemoveEmail(int indexOrId)
        {
            var item = _emails.FirstOrDefault(e => e.Id == indexOrId) ?? (_emails.ElementAtOrDefault(indexOrId));
            if (item != null) _emails.Remove(item);
        }




        // Search across names, city, and contact details (robust, case-insensitive)
        public bool Matches(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return false;
            query = query.Trim();

            var comp = StringComparison.OrdinalIgnoreCase;

            if (!string.IsNullOrEmpty(FirstName) && FirstName.IndexOf(query, comp) >= 0) return true;
            if (!string.IsNullOrEmpty(LastName) && LastName.IndexOf(query, comp) >= 0) return true;
            

            if (_phones.Any(p => !string.IsNullOrEmpty(p.num) && p.num.IndexOf(query, comp) >= 0)) return true;
            if (_emails.Any(e => !string.IsNullOrEmpty(e.emailaddress) && e.emailaddress.IndexOf(query, comp) >= 0)) return true;
            if (_addresses.Any(a => !string.IsNullOrEmpty(a.Place) && a.Place.IndexOf(query, comp) >= 0)) return true;

            return false;
        }

        // Full multi-line display for console
        public string ShowFull()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"{Id}: {FirstName} {LastName} ({Gender}) -  - Added: {adddate:yyyy-MM-dd HH:mm}");
            if (_phones.Count > 0)
            {
                sb.AppendLine("  Phones:");
                foreach (var p in _phones) sb.AppendLine($"    - {p.GetFullDetails()}");
            }
            if (_emails.Count > 0)
            {
                sb.AppendLine("  Emails:");
                foreach (var e in _emails) sb.AppendLine($"    - {e.GetFullDetails()}");
            }
            if (_addresses.Count > 0)
            {
                sb.AppendLine("  Addresses:");
                foreach (var a in _addresses) sb.AppendLine($"    - {a.GetFullDetails()}");
            }
            return sb.ToString();
        }

        public override string ToString()
        {
            return $"{Id}: {FirstName} {LastName} ({Gender})";
        }
    }

}

