using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyCashİdentityProjectDtoLayer.Dtos.AppUserDtos
{
    public class AppUserRegisterDto
    {
        //[Required(ErrorMessage = "Name is required.")]
        //[Display(Name = "Name:")]
        //[MaxLength(30,ErrorMessage = "Max 30 char")]
        public string? Name { get; set; }
        public string? Surname { get; set; } 
        public string? Email { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }

    }
}


//ad soyad username email şifre confirmpassoword
