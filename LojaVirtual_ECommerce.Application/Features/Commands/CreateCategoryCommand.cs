using MediatR;
using System;

namespace LojaVirtual_ECommerce.Application.Features.Commands
{
    public class CreateCategoryCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
    }
}
