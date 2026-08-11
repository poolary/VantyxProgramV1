using ECommerce.Dto.Request;
using FluentValidation;

namespace ECommerce.Validators.Rules;

    public class RegisterUserDtoValidatorRules : AbstractValidator<RegisterUserRequestDto>
    {
            internal static byte IdadeMinima = 15;
            public RegisterUserDtoValidatorRules()
            {
                RuleFor(x => x.Nome)
                    .NotEmpty().WithMessage("Insira um nome válido")
                    .NotNull().WithMessage("Insira um nome válido");
                RuleFor(x => x.Sobrenome)
                    .NotEmpty().WithMessage("Insira um sobrenome válido")
                    .NotNull().WithMessage("Insira um sobrenome válido");
                RuleFor(x => x.Password)
                    .MinimumLength(10)
                    .NotNull().WithMessage("Sua senha deve ter no mínimo 10 caracteres e é obrigatória.")
                    .NotEmpty().WithMessage("Sua senha deve ter no mínimo 10 caracteres e é obrigatória.").
                    Matches(@"[0-9]+").WithMessage("Sua senha deve ter no mínimo um número.").
                    Matches(@"[A-Z]+").WithMessage("Sua senha deve ter no mínimo uma letra maiúscula.").
                    Matches(@"[a-z]+").WithMessage("Sua senha deve ter no mínimo uma letra minúscula.").
                    Matches(@"[@!#%¨&*-+=_<>:$().,;~^´`[\]/?|\\'""]+").WithMessage("Sua senha ter no mínimo um caracter especial.");
                RuleFor(x => x.Email)
                    .NotEmpty().WithMessage("O endereço de email é obrigatório e não pode ser nulo.")
                    .NotNull().WithMessage("O endereço de email é obrigatório e não pode ser nulo.")
                    .EmailAddress().WithMessage("Formato de email incorreto.")
;
                RuleFor(x => x.Idade)
                    .NotEmpty().WithMessage("Nullable exception")
                    .GreaterThan(IdadeMinima).WithMessage("Somente maiores de 16 anos.");
                RuleFor(x => x.UserName)
                    .NotEmpty().WithMessage("Insira um username válido")
                    .NotNull().WithMessage("Insira um username válido");
                RuleFor(x => x.ConfirmPassword)
                    .Equal(x => x.Password).WithMessage("A confirmação deve ser igual à senha definida.")
                    .NotEmpty().WithMessage("A confirmação deve ser igual à senha definida.")
                    .NotNull().WithMessage("A confirmação deve ser igual à senha definida.");
            }
    }

