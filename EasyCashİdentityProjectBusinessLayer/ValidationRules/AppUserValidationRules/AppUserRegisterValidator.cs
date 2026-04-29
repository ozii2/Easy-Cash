using EasyCashİdentityProjectDtoLayer.Dtos.AppUserDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectBusinessLayer.ValidationRules.AppUserValidationRules
{
    public class AppUserRegisterValidator : AbstractValidator<AppUserRegisterDto>
    {
        public AppUserRegisterValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty");
            RuleFor(x => x.Name).MinimumLength(2).WithMessage("Name cannot be less than 2 characters");
            RuleFor(x => x.Name).MaximumLength(30).WithMessage("Name cannot be more than 30 characters");

            RuleFor(x => x.Surname).NotEmpty().WithMessage("Surname cannot be empty");

            RuleFor(x => x.Username).NotEmpty().WithMessage("Username cannot be empty");

            RuleFor(x => x.Email).NotEmpty().WithMessage("Email cannot be empty");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Please enter a valid email address");

            RuleFor(x => x.Password).NotEmpty().WithMessage("Password cannot be empty");

            RuleFor(x => x.ConfirmPassword).NotEmpty().WithMessage("Confirm password cannot be empty");
            RuleFor(x => x.ConfirmPassword).Equal(y => y.Password).WithMessage("Password and Confirm Password must match");
        }
    }
}
