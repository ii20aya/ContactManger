using ContactManger.Models;
using ContactManger.Services;
namespace ContactManger
{
     class Program
    {
        static ContactManger.Services.ContactManager cm = new ContactManger.Services.ContactManager();
        static void Main()
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nContact Manager");
                Console.WriteLine("1. Add user");
                Console.WriteLine("2. Show all");
                Console.WriteLine("3. Search");
                Console.WriteLine("4. Delete");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();
            
                switch (choice)
                {
                    case "1":
                        AddUser();
                        break;
                    case "2":
                        ShowAll();
                        break;
                    case "3":
                        Search();
                        break;
                    case "4":
                        Delete();
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            
            }
            }


        /*
         static void AddUser()
            {
                Console.Write("First name: "); var fn = Console.ReadLine();
                Console.Write("Last name: "); var ln = Console.ReadLine();
                Console.Write("Gender (Male/Female/Other): "); var g = Console.ReadLine();
                Enum.TryParse<Gender>(g, true, out var gender);
                Console.Write("City: "); var city = Console.ReadLine();

                var user = new User(fn, ln, gender, city);
                manager.AddUser(user);
                Console.WriteLine("Added: " + user.Show());
            }
         */
        // want like this AddUser()

        static void AddUser()
        {
                       Console.Write("First name: "); var fn = Console.ReadLine();
            Console.Write("Last name: "); var ln = Console.ReadLine();
            //input from user city , gender
            Console.Write("Gender (Male/Female/Other): "); var g = Console.ReadLine();
            //use tryparse to convert string to enum
            Enum.TryParse<Gender>(g, true , out var gender);
            Console.Write("City: "); var city = Console.ReadLine();
            //phone , email?

            var user = new User(fn , ln , gender , city);
           //want manager to add this user 
          
            cm.AddUser(user);
            Console.WriteLine("Added: " + user.showBasicInfo());
        }


        static void ShowAll()
        {
            Console.WriteLine($"\nTotal users: {cm.Count}");
            foreach (var user in cm.GetUsers())
            {
                Console.WriteLine(user.showBasicInfo());
            }
        }
        static void Search()
        {
            Console.Write("Enter search term: ");
            var term = Console.ReadLine();
            var results = cm.SearchUsers(term);
            Console.WriteLine($"\nFound {results.Count()} users:");
            foreach (var user in results)
            {
                Console.WriteLine(user.showBasicInfo());
            }
        }
       // search / delet function 
               static void Delete()
        {
            Console.Write("Enter user ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                cm.DeleteUser(id);
                Console.WriteLine($"User with ID {id} deleted.");
            }
            else
            {
                Console.WriteLine("Invalid ID.");
            }
        }

       

    }
}
