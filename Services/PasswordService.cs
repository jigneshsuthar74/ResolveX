

// Provides PasswordHasher and PasswordVerificationResult classes
using Microsoft.AspNetCore.Identity;

// Provides access to our database-generated User class
using ResolveX.Models;

namespace ResolveX.Services
{
    // This class handles password hashing and password verification
    public class PasswordService : IPasswordService
    {
        // Creates a private field that stores a reference to a PasswordHasher<User> object.
        // readonly means we can assign this field in the constructor,
        // but we cannot assign a different object to it later.
        private readonly PasswordHasher<User> _passwordHasher;

        // Constructor: automatically executes when a PasswordService object is created
        public PasswordService()
        {
            // Creates a new PasswordHasher<User> object and stores its reference
            // in the _passwordHasher field.
            _passwordHasher = new PasswordHasher<User>();
        }

        // This method converts a normal password into a secure password hash.
        // It returns the generated hash as a string.
        public string HashPassword(User user, string password)
        {
            // Calls the HashPassword method of the PasswordHasher object.
            // user: the user object associated with this password.
            // password: the original password entered by the user.
            // The generated hash is returned.
            return _passwordHasher.HashPassword(user, password);
        }

        // This method checks whether the entered password matches the stored hash.
        // It returns true if verification succeeds, otherwise false.
        public bool VerifyPassword(User user, string password)
        {
            // Checks the entered password against the stored password hash.
            var result = _passwordHasher.VerifyHashedPassword(
                user,               // User object
                user.PasswordHash,  // Previously stored password hash from the database
                password            // Password entered during login
            );

            // If verification result is Failed, return false.
            // Otherwise, return true.
            return result != PasswordVerificationResult.Failed;
        }
    }
}
