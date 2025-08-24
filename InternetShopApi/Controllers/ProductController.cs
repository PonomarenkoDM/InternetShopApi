using InternetShopApi.Contract.Requests;
using InternetShopApi.Contract.Responses;
using InternetShopApi.Service.Commands;
using InternetShopApi.Services;
using InternetShopApi.Services.Commands;
using Microsoft.AspNetCore.Mvc;


namespace InternetShopApi.Api.Controllers
{
    [ApiVersion("1.0")]
    [Route("v{version:apiVersion}/[Controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProductAsync([FromServices] IRequestHandler<IList<ProductResponse>> getProductQuery)
        {
            return Ok(await getProductQuery.Handle());
        }

        [HttpPost]
        public async Task<IActionResult> UpserProductAsync([FromServices] IRequestHandler<UpsertorUpdateProductCommand, ProductResponse> upsertProductCommand, [FromBody] UpsertProductReguest request)
        {
            var product = await upsertProductCommand.Handle(new UpsertorUpdateProductCommand
            {
                ProductId = request.ProductId,
                Title = request.Title,
                Description = request.Description,
                ReleaseDate = request.ReleaseDate
            });

            return Ok(product);
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> DeleteProductById(int productId, [FromServices] IRequestHandler<DeleteProductCommand, bool> deleteProductByIdCommand)
        {
            var result = await deleteProductByIdCommand.Handle(new DeleteProductCommand { ProductId = productId });

            if (result)
            {
                return Ok(result);
            }

            return NotFound();
        }
    }
}
