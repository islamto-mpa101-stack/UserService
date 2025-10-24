using System;

namespace UserManagement
{
    
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public User(int id, string name, string email)
        {
            Id = id;
            Name = name;
            Email = email;
        }

        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Email: {Email}";
        }
    }

    
    public class UserService
    {
        private User[] users;

        
        public UserService()
        {
            users = new User[]
            {
                new User(1, "Alice", "alice@example.com"),
                new User(2, "Bob", "bob@example.com"),
                new User(3, "Charlie", "charlie@example.com"),
                new User(4, "Diana", "diana@example.com"),
                new User(5, "Ethan", "ethan@example.com")
            };
        }

        
        public void Create(User user)
        {
            if (GetById(user.Id) != null)
            {
                Console.WriteLine($" User with Id {user.Id} already exists!");
                return;
            }

            Array.Resize(ref users, users.Length + 1);
            users[users.Length - 1] = user;
            Console.WriteLine($" User '{user.Name}' created successfully!");
        }

        
        public User GetById(int id)
        {
            foreach (var u in users)
            {
                if (u.Id == id)
                    return u;
            }
            return null;
        }

        
        public User[] GetAll()
        {
            return users;
        }

        
        public void Delete(int id)
        {
            int index = Array.FindIndex(users, u => u.Id == id);
            if (index == -1)
            {
                Console.WriteLine($" User with Id {id} not found!");
                return;
            }

            for (int i = index; i < users.Length - 1; i++)
            {
                users[i] = users[i + 1];
            }

            Array.Resize(ref users, users.Length - 1);
            Console.WriteLine($" User with Id {id} deleted successfully!");
        }
    }

    
    class Program
    {
        static void Main()
        {
            UserService userService = new UserService();

            Console.WriteLine(" Current users:");
            foreach (var u in userService.GetAll())
                Console.WriteLine(u);

            Console.WriteLine("\n Create a new user:");

            Console.Write("Enter Id: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Email: ");
            string email = Console.ReadLine();

            userService.Create(new User(id, name, email));

            Console.WriteLine("\n Updated users list:");
            foreach (var u in userService.GetAll())
                Console.WriteLine(u);
        }
    }
}