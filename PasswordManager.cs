using System;

namespace SavingInterface
{
    class PasswordManager : IDisplayable, IResetable
    {
        // Symbol used for the header line
        public string HeaderSymbol { get; } = "-";

        // Backing field for storing the password
        private string _password;

        // Indicates whether the password should be hidden
        public bool Hidden { get; private set; }

        // Constructor to initialise password manager
        public PasswordManager(string password, bool hidden)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
            {
                Console.WriteLine("\nInitial password must be at least 8 characters. Setting empty password.");
                _password = "";
            }
            else
            {
                _password = password;
            }

            Hidden = hidden;
        }

        // Display the password with a header
        public void Display()
        {
            Console.WriteLine("\nPassword");
            Console.WriteLine(new string(HeaderSymbol[0], 8)); // header line

            if (Hidden)
            {
                Console.WriteLine("********");
            }
            else
            {
                Console.WriteLine(_password);
            }
        }

        // Reset the password and hidden flag
        public void Reset()
        {
            _password = "";
            Hidden = false;
        }

        // Attempt to change the password
        public bool ChangePassword(string oldPass, string newPass)
        {
            // Check if old password matches
            if (_password != oldPass)
                return false;

            // Validate new password length
            if (string.IsNullOrEmpty(newPass) || newPass.Length < 8)
            {
                Console.WriteLine("New password must be at least 8 characters");
                return false;
            }

            // Update the password
            _password = newPass;
            return true;
        }
    }
}