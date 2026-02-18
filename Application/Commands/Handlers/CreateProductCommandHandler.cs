using MediatR;
using CleanCQRSPOC.Presentation.Models;
using CleanCQRSPOC.Domain.Entities;
using CleanCQRSPOC.Infrastructure.Persistence;
using CleanCQRSPOC.Domain.Events;

namespace CleanCQRSPOC.Application.Commands.Handlers
{
    public class CreateProductCommandHandler(AppDbContext context, IMediator mediator) : IRequestHandler<CreateProductCommand, ProductDto>
    {
        private readonly AppDbContext _context = context;
        private readonly IMediator _mediator = mediator;

        public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product
            {
                Name = request.Name,
                Price = request.Price
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync(cancellationToken);

            // Publish domain event
            await _mediator.Publish(new ProductCreatedEvent(product.Id, product.Name), cancellationToken);

            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };
        }
    }
}