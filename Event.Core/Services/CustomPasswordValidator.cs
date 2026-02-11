using Event.Core.Entities;
using Microsoft.AspNetCore.Identity;

namespace Event.Core.Services
{
    public class CustomPasswordValidator : IPasswordValidator<User>
    {
        public Task<IdentityResult> ValidateAsync(UserManager<User> manager, User user, string password)
        {
            var errors = new List<IdentityError>();

            // Password must be at least 8 characters
            if (password.Length < 8)
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordTooShort",
                    Description = "Password must be at least 8 characters long."
                });
            }

            // Password must contain at least one uppercase letter
            if (!password.Any(char.IsUpper))
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordRequiresUpper",
                    Description = "Password must contain at least one uppercase letter."
                });
            }

            // Password must contain at least one lowercase letter
            if (!password.Any(char.IsLower))
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordRequiresLower",
                    Description = "Password must contain at least one lowercase letter."
                });
            }

            // Password must contain at least one digit
            if (!password.Any(char.IsDigit))
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordRequiresDigit",
                    Description = "Password must contain at least one digit."
                });
            }

            // Password must contain at least one special character
            if (!password.Any(c => !char.IsLetterOrDigit(c)))
            {
                errors.Add(new IdentityError
                {
                    Code = "PasswordRequiresNonAlphanumeric",
                    Description = "Password must contain at least one special character."
                });
            }

            return errors.Count == 0 ?
                Task.FromResult(IdentityResult.Success) :
                Task.FromResult(IdentityResult.Failed(errors.ToArray()));
        }
    }
}