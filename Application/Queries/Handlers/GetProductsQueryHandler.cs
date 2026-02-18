using MediatR;
using Microsoft.EntityFrameworkCore;
using CleanCQRSPOC.Infrastructure.Persistence;
using CleanCQRSPOC.Presentation.Models;

namespace CleanCQRSPOC.Application.Queries.Handlers;

public class GetProductsQueryHandler(AppDbContext context) : IRequestHandler<GetProductsQuery, List<ProductDto>>
{
    private readonly AppDbContext _context = context;

    public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price
            })
            .ToListAsync(cancellationToken);
    }
}