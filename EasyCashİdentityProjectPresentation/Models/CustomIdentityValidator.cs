using Microsoft.AspNetCore.Identity;

namespace EasyCashİdentityProjectPresentation.Models
{
    public class CustomIdentityValidator:IdentityErrorDescriber
    {
        public override IdentityError PasswordTooShort(int lenght)
        {
            return new IdentityError
            {
                Code = nameof(PasswordTooShort),
                Description = $"Password must be more than {lenght}."
            };
        }

        public override IdentityError PasswordRequiresUpper()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresDigit),
                Description = "Min 1 upper letter"
            };
        }


        public override IdentityError PasswordRequiresLower()
        {
            return new IdentityError
            {
                    Code = nameof(PasswordRequiresLower),
                    Description = "Min 1 lower letter"
            };
        }

        public override IdentityError PasswordRequiresDigit()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresDigit),
                Description = "Min 1 digit"
            };
        }
        public override IdentityError PasswordRequiresNonAlphanumeric()
        {
            return new IdentityError
            {
                Code = nameof(PasswordRequiresNonAlphanumeric),
                Description = "Min 1 non alphanumeric character"
            };
        }




    }
}
