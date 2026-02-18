using MediatR;
using CleanCQRSPOC.Presentation.Models;
using CleanCQRSPOC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanCQRSPOC.Application.Commands.Handlers
{
    public class UpdateProductCommandHandler(AppDbContext context) : IRequestHandler<UpdateProductCommand, ProductDto?>
    {
        private readonly AppDbContext _context = context;

        public async Task<ProductDto?> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
            if (product == null) return null;
            product.Name = request.Name;
            product.Price = request.Price;
            await _context.SaveChangesAsync(cancellationToken);
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };
        }
    }
}