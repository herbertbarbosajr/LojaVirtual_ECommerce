using FluentValidation;
using LojaVirtual_ECommerce.Application.DTOs;

namespace LojaVirtual_ECommerce.Application.Validators
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Nome é obrigatório")
                .Length(2, 50).WithMessage("Nome deve ter entre 2 e 50 caracteres");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("URL da imagem é obrigatória")
                .Must(BeAValidUrl).WithMessage("URL da imagem deve ser válida");
        }

        private bool BeAValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
}
