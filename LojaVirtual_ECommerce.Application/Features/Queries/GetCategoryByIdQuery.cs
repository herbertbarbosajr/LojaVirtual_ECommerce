using MediatR;
using LojaVirtual_ECommerce.Domain.Entities;
using System;

namespace LojaVirtual_ECommerce.Application.Features.Queries
{
    public class GetCategoryByIdQuery : IRequest<Category>
    {
        public Guid Id { get; set; }
    }
}
