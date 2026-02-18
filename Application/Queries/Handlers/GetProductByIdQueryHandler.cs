using MediatR;
using CleanCQRSPOC.Presentation.Models;
using CleanCQRSPOC.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanCQRSPOC.Application.Queries.Handlers
{
    public class GetProductByIdQueryHandler(AppDbContext context) : IRequestHandler<GetProductByIdQuery, ProductDto?>
    {
        private readonly AppDbContext _context = context;

        public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
            if (product == null) return null;
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price
            };
        }
    }
}