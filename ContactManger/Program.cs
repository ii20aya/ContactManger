using ContactManger.Models;
using ContactManger.Services;
namespace ContactManger
{
    class Program
    {
        static ContactManager manager = new ContactManager();

        static void Main()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Contact Manager ===");
                Console.WriteLine("1) Add user");
                Console.WriteLine("2) Show all");
                Console.WriteLine("3) Search");
                Console.WriteLine("4) Delete user");
                Console.WriteLine("0) Exit");
                Console.Write("Choose: ");
                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1": AddUserFlow(); break;
                    case "2": ShowAll(); break;
                    case "3": SearchFlow(); break;
                    case "4": DeleteFlow(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        static void AddUserFlow()
        {
            var fn = ReadNonEmpty("First name: ");
            var ln = ReadNonEmpty("Last name: ");
            var gender = ReadGender("Gender (Male/Female/Other) [Other]: ");
            var city = ReadOptional("City (optional): ");

            var user = new User(fn, ln, gender);

            // Add phones
            while (ReadYesNo("Add phone? (y/n): "))
            {
                var number = ReadNonEmpty("  Phone number: ");
                var type = ReadOptional("  Type (Mobile/Home/Work) [Mobile]: ", "Mobile");
                var desc = ReadOptional("  Description (optional): ");
                user.AddPhone(new Phone(number, type, desc));
                Console.WriteLine("  Phone added.");
            }

            // Add emails
            while (ReadYesNo("Add email? (y/n): "))
            {
                var email = ReadNonEmpty("  Email address: ");
                var type = ReadOptional("  Type (Personal/Work) [Personal]: ", "Personal");
                var desc = ReadOptional("  Description (optional): ");
                user.AddEmail(new Email(email, type, desc));
                Console.WriteLine("  Email added.");
            }

            // Add addresses
            while (ReadYesNo("Add address? (y/n): "))
            {
                var place = ReadNonEmpty("  Address place (street/city): ");
                var type = ReadOptional("  Type (Home/Work) [Home]: ", "Home");
                var desc = ReadOptional("  Description (optional): ");
                user.AddAddress(new Address(place, type, desc));
                Console.WriteLine("  Address added.");
            }

            manager.AddUser(user);
            Console.WriteLine($"User added with Id {user.Id}.");
        }

        static void ShowAll()
        {
            var all = manager.GetAll();
            if (!all.Any()) { Console.WriteLine("No users."); return; }
            foreach (var u in all) Console.WriteLine(u.ShowFull());
        }

        static void SearchFlow()
        {
            var q = ReadNonEmpty("Search query: ");
            var results = manager.Search(q);
            if (!results.Any()) { Console.WriteLine("No matches."); return; }
            foreach (var r in results) Console.WriteLine(r.ShowFull());
        }

        static void DeleteFlow()
        {
            ShowAllShort();
            var input = ReadNonEmpty("Enter Id to delete: ");
            if (!int.TryParse(input, out var id))
            {
                Console.WriteLine("Invalid Id. Must be a number.");
                return;
            }
            if (manager.DeleteUser(id)) Console.WriteLine("Deleted.");
            else Console.WriteLine("Not found.");
        }

        // Show short list (Id + name) to help delete
        static void ShowAllShort()
        {
            var all = manager.GetAll();
            foreach (var u in all) Console.WriteLine(u.ToString());
        }

        // Helpers for reading input
        static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("Input required.");
            }
        }

        static string ReadOptional(string prompt, string defaultValue = "")
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(s)) return defaultValue;
            return s.Trim();
        }

        static bool ReadYesNo(string prompt)
        {
            Console.Write(prompt);
            var s = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            return s == "y" || s == "yes";
        }

        static Gender ReadGender(string prompt)
        {
            Console.Write(prompt);
            var s = (Console.ReadLine() ?? "").Trim();
            if (Enum.TryParse<Gender>(s, true, out var g)) return g;
            return Gender.None;
        }

    }
}
