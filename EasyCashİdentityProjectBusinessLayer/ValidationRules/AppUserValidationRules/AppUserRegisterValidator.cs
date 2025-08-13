using EasyCashİdentityProjectDtoLayer.Dtos.AppUserDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectBusinessLayer.ValidationRules.AppUserValidationRules
{
    internal class AppUserRegisterValidator : AbstractValidator<AppUserRegisterDto>
    {
          public AppUserRegisterValidator() {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name can not passed");
            RuleFor(x => x.Surname).NotEmpty().WithMessage("Surname can not passed");
            RuleFor(x => x.Username).NotEmpty().WithMessage("Username can not passed");
            RuleFor(x => x.Email).NotEmpty().WithMessage("Emial can not passed");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password can not passed");
            RuleFor(x => x.ConfirmPassword).NotEmpty().WithMessage("Confirmed password can not passed");
            RuleFor(x => x.Name).MaximumLength(30).WithMessage("Name can not be more than 30 characters");
            RuleFor(x => x.Name).MinimumLength(30).WithMessage("Name can not be less than 2 characters");
            RuleFor(x=> x.ConfirmPassword).Equal(y => y.Password).WithMessage("Password and Confirm Password must be same");
            RuleFor(x => x.Email).EmailAddress().WithMessage("Please enter a valid email address");

        }

    }
}
