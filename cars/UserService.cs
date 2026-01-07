using System;
using System.IO;
using System.Linq;

namespace cars
{
    public static class UserService
    {
        // FIX 1: Added "users.txt" to the path so we point to a file, not just a folder.
        private static string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\cars\\Data\\users.txt");

        // Save a new user to the file
        public static bool RegisterUser(string username, string password, string phone)
        {
            // FIX 2: Ensure the file exists before reading (to avoid crashes on first run)
            EnsureFileExists();

            // FIX 3: Check if user already exists
            if (UserExists(username))
            {
                return false; // Registration failed, user exists
            }

            // FIX 4: Prevent usage of the delimiter in the data
            if (username.Contains("|") || password.Contains("|"))
            {
                throw new ArgumentException("Username and Password cannot contain the pipe character '|'");
            }

            // Format: Username|Password|Phone
            string line = $"{username}|{password}|{phone}{Environment.NewLine}";
            File.AppendAllText(filePath, line);
            return true;
        }

        // Check if user exists and password is correct
        public static bool AuthenticateUser(string username, string password, out Utilisateur userObject)
        {
            userObject = null;

            if (!File.Exists(filePath))
                return false;

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                // specific check to skip empty lines
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split('|');
                if (parts.Length >= 3)
                {
                    string storedUser = parts[0];
                    string storedPass = parts[1];
                    string storedPhone = parts[2];

                    // Simple string comparison
                    if (storedUser == username && storedPass == password)
                    {
                        // User found! Create the object
                        // Note: We usually don't pass the password back into the object for security
                        userObject = new Utilisateur(storedUser, "", storedPhone);
                        return true;
                    }
                }
            }
            return false;
        }

        // Helper to check if a username exists
        private static bool UserExists(string username)
        {
            if (!File.Exists(filePath)) return false;

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split('|');
                if (parts.Length > 0 && parts[0] == username)
                {
                    return true;
                }
            }
            return false;
        }

        private static void EnsureFileExists()
        {
            string directory = Path.GetDirectoryName(filePath);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }
        }
    }
}