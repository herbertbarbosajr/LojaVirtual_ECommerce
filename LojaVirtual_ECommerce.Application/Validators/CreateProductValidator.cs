using FluentValidation;
using LojaVirtual_ECommerce.Application.DTOs;

namespace LojaVirtual_ECommerce.Application.Validators
{
    public class CreateProductValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Nome é obrigatório")
                .Length(2, 100).WithMessage("Nome deve ter entre 2 e 100 caracteres");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Descrição é obrigatória")
                .Length(10, 500).WithMessage("Descrição deve ter entre 10 e 500 caracteres");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Preço unitário deve ser maior que zero");

            RuleFor(x => x.Stock)
                .GreaterThanOrEqualTo(0).WithMessage("Estoque deve ser maior ou igual a zero");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("URL da imagem é obrigatória")
                .Must(BeAValidUrl).WithMessage("URL da imagem deve ser válida");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("ID da categoria é obrigatório");
        }

        private bool BeAValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }
    }
}
