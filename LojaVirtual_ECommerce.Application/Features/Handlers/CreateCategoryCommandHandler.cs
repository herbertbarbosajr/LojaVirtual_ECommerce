using MediatR;
using LojaVirtual_ECommerce.Domain.Entities;
using LojaVirtual_ECommerce.Domain.Interfaces;
using LojaVirtual_ECommerce.Application.Features.Commands;
using System.Threading;
using System.Threading.Tasks;

namespace LojaVirtual_ECommerce.Application.Features.Handlers
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
    {
        private readonly IRepository<Category> _categoryRepository;

        public CreateCategoryCommandHandler(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = new Category(request.Name, request.ImageUrl);
            await _categoryRepository.AddAsync(category);
            return category.Id;
        }
    }
}
