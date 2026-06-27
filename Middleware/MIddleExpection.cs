using System;
using System.Collections.Generic;
using System.Text;
using ECommerce.Model;
using FluentValidation;
using ECommerce.Dto;

namespace ECommerce.Middleware
{
    public class UserValidate : AbstractValidator<UserEntity>
    {
        public UserValidate() 
        {
            RuleFor(x => x.Nome).NotEmpty().WithMessage("Insira um nome válido");
            RuleFor(x => x.Sobrenome).NotEmpty().WithMessage("Insira um sobrenome válido");
        }
    }
    public class UserDtoValidate : AbstractValidator<UserDto> 
    {
        public UserDtoValidate()
        {
            RuleFor(x => x.Nome).NotEmpty().WithMessage("Insira um nome válido");
            RuleFor(x => x.Sobrenome).NotEmpty().WithMessage("Insira um sobrenome válido");
            RuleFor(x => x.Password).MinimumLength(10).WithMessage("Sua senha ter no mínimo 10 caracteres.").
                Matches(@"[0-9]+").WithMessage("Sua senha ter no mínimo um número.").
                Matches(@"[A-Z]+").WithMessage("Sua senha ter no mínimo uma letra maiúscula.").
                Matches(@"[a-z]+").WithMessage("Sua senha ter no mínimo uma letra minúscula.").
                Matches(@"[@!#%¨&*-+=_<>:$().,;~^´`[\]/?|\\'""]+").WithMessage("Sua senha ter no mínimo um caracter especial.");
        }
    }
}
