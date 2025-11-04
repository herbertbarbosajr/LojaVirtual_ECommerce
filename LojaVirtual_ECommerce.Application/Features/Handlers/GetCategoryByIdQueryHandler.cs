using MediatR;
using LojaVirtual_ECommerce.Domain.Entities;
using LojaVirtual_ECommerce.Domain.Interfaces;
using LojaVirtual_ECommerce.Application.Features.Queries;
using System.Threading;
using System.Threading.Tasks;

namespace LojaVirtual_ECommerce.Application.Features.Handlers
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Category>
    {
        private readonly IRepository<Category> _categoryRepository;

        public GetCategoryByIdQueryHandler(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<Category> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            return await _categoryRepository.GetByIdAsync(request.Id);
        }
    }
}
