using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ContactManger.Models;

namespace ContactManger.Services
{
    public class ContactManager
    {

        private List<User> _user = new List<User>();
        public int Count => _user.Count;

        //public void AddUser(User user)
        //{
        //    _user.Add(user);
        //}

        public void AddUser(User u) => _user.Add(u); //expression body definition

        public void DeleteUser(int id)
        {
            var user = _user.FirstOrDefault(u => u.Id == id);
            if (user != null)
                _user.Remove(user);
        }
        public IEnumerable<User> GetUsers() => _user; //expression body definition  
        public IEnumerable<User> SearchUsers(string term) => _user.Where(u => u.matches(term)); //expression body definition
    }
}
