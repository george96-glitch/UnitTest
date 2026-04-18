using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace UnitTest_XUnit.Model
{
    public class RegisterService
    {
        // Simulate a simple in-memory user store
        private readonly List<User> _users = new List<User>();

        public bool Register(string username, string password)
        {
            // Validation rules
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            if (username.Length < 3 || username.Length > 20)
                return false;

            if (password.Length < 4)
                return false;

            // Check if username already exists
            if (_users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
                return false;

            // Register new user
            _users.Add(new User { Username = username, Password = password });
            return true;
        }

        public bool UserExists(string username)
        {
            return _users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        }

        private class User
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }
    }
}
