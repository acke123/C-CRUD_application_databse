using System.Collections.Generic;

namespace TestCRUDApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List<User> users = new List<User>();
            users.Add(new User() { Id = 1, Name = "Aleksandar", Email = "a@gmail.com" });

            int optionNumber = getOptionNumber();
            while (optionNumber != 0) {
                switch (optionNumber)
                {
                    case 1:
                        User newUser = addNewUser(users);
                        users.Add(newUser);
                        optionNumber = getOptionNumber();
                        break;
                    case 2:
                        displayAllUsers(users);
                        optionNumber = getOptionNumber();
                        break;
                    case 3:
                        editEmail(users);
                        optionNumber = getOptionNumber();
                        break;
                    case 4:
                        deleteUser(users);
                        optionNumber = getOptionNumber();
                        break;
                    default:
                        Console.WriteLine("Unknown option, please try again.");
                        optionNumber = getOptionNumber();
                        break;
                }
            }
        }

        static bool checkExistingRow(string inputId, List<User> users)
        {
            if (!int.TryParse(inputId, out int id))
            {
                return true;
            }

            foreach (User userRow in users)
            {
                if (userRow.Id == id)
                {
                    return true;
                }
            }
            return false;
        }

        static User addNewUser(List<User> users)
        {
            Console.WriteLine("Enter user ID");
            int id;
            string input = Console.ReadLine();
            bool rowStatus = checkExistingRow(input, users);
            while (!int.TryParse(input, out id) || rowStatus)
            {
                Console.WriteLine("Invalid input. Please enter a number for the ID:");
                input = Console.ReadLine();
                rowStatus = checkExistingRow(input, users);
            }

            Console.WriteLine("Enter the user's name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter the user's email:");
            string email = Console.ReadLine();

            User newUser = new User {
                Id = id,
                Name = name,
                Email = email
            };
            Console.WriteLine("You have successfully added the user");
            return newUser;
        }

        static int getOptionNumber()
        {
            Console.WriteLine("Select a display option\r\n\r\n" +
"1 → add user\r\n\r\n2 → show all users\r\n\r\n3 → edit email\r\n\r\n4 → delete user\r\n\r\n0 → exit the program"
                );

            string option = Console.ReadLine();
            int optionNumber;
            while (string.IsNullOrWhiteSpace(option) || !int.TryParse(option, out optionNumber))
            {
                Console.WriteLine("Enter the option correctly");
                option = Console.ReadLine();
            }
            return optionNumber;
        }

        static void displayAllUsers(List<User> users)
        {
            foreach (User userRow in users)
            {
                Console.WriteLine($"ID: {userRow.Id}, Name: {userRow.Name}, Email: {userRow.Email}");
            }
        }

        static void editEmail(List<User> users)
        {
            foreach (User userRow in users)
            {
                Console.WriteLine($"ID: {userRow.Id}, Name: {userRow.Name}, Email: {userRow.Email}");
            }
            Console.WriteLine("Enter the user ID whose email you want to change");
            string idInput = Console.ReadLine();
            int rowId;
            while (string.IsNullOrWhiteSpace(idInput) || !int.TryParse(idInput, out rowId))
            {
                Console.WriteLine("Enter the option correctly");
                idInput = Console.ReadLine();
            }
            Console.WriteLine("Enter a new email for the selected user");
            string newEmail = Console.ReadLine();
            foreach (User userRow in users)
            {
                if (userRow.Id == rowId)
                {
                    userRow.Email = newEmail;
                    Console.WriteLine("Email changed successfully");
                    break;
                }
            }
        }

        static void deleteUser(List<User> users)
        {
            foreach (User userRow in users)
            {
                Console.WriteLine($"ID: {userRow.Id}, Name: {userRow.Name}, Email: {userRow.Email}");
            }
            Console.WriteLine("Enter the user ID you want to delete");
            string idInput = Console.ReadLine();
            int rowId;
            while (string.IsNullOrWhiteSpace(idInput) || !int.TryParse(idInput, out rowId))
            {
                Console.WriteLine("Enter the option correctly");
                idInput = Console.ReadLine();
            }

            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Id == rowId)
                {
                    users.RemoveAt(i);
                    Console.WriteLine("User deleted successfully");
                    break;
                }
            }
        }
    }
}
