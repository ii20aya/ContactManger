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

        private readonly List<User> _users = new List<User>();

        public int Count => _users.Count;

        public void AddUser(User u)
        {
            if (u == null) throw new System.ArgumentNullException(nameof(u));
            _users.Add(u);
        }

        public IEnumerable<User> GetAll() => _users.ToList();

        public User? GetById(int id) => _users.FirstOrDefault(x => x.Id == id);

        // Search delegates to User.Matches
        public IEnumerable<User> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return Enumerable.Empty<User>();
            return _users.Where(u => u.Matches(query));
        }

        public bool DeleteUser(int id)
        {
            var u = GetById(id);
            if (u == null) return false;
            return _users.Remove(u);
        }
    }
}
