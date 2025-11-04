using FluentValidation;
using LojaVirtual_ECommerce.Application.DTOs;

namespace LojaVirtual_ECommerce.Application.Validators
{
    public class CreateUserValidator : AbstractValidator<CreateUserDto>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithMessage("Nome de usuário é obrigatório")
                .Length(3, 50).WithMessage("Nome de usuário deve ter entre 3 e 50 caracteres")
                .Matches("^[a-zA-Z0-9_]+$").WithMessage("Nome de usuário deve conter apenas letras, números e underscores");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email é obrigatório")
                .EmailAddress().WithMessage("Email deve ser válido");

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("Senha é obrigatória")
                .MinimumLength(6).WithMessage("Senha deve ter pelo menos 6 caracteres");

            RuleFor(x => x.Role)
                .IsInEnum().WithMessage("Função deve ser um valor válido do enum UserRole");
        }
    }
}
