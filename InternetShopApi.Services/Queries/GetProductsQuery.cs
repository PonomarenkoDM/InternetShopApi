using InternetShopApi.Contract.Responses;
using InternetShopApi.Data.Context;
using Microsoft.EntityFrameworkCore;
using InternetShopApi.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternetShopApi.Services.Queries
{
    public class GetProductsQuery: IRequestHandler<IList<ProductResponse>>
    {
        private readonly InternetShopContext _context;
        public GetProductsQuery(InternetShopContext context)
        {
            _context = context;
        }
        public async Task<IList<ProductResponse>> Handle(CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .AsNoTracking()
                .Select(x => new ProductResponse
                {
                    ProductId = x.ProductId,
                   Title = x.Title,
                   Description = x.Description,
                   ReleaseDate = x.ReleaseDate
                }).ToListAsync(cancellationToken);
        }
    }
}
