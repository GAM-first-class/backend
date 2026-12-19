using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using ModShop.Dtos;
using ModShop.IServices;

namespace ModShop.Controllers
{
    [ApiController]
    [Route("Product")]
    public sealed class ProductController : ControllerBase
    {
        private readonly IProductService ProductService;
        private readonly ILogger<ProductController> logger;

        public ProductController(IProductService ProductService, ILogger<ProductController> logger)
        {
            this.ProductService = ProductService;
            this.logger = logger;
        }

        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create([FromQuery] CreateProductRequest request,
            [FromServices] IValidator<CreateProductRequest> validator, CancellationToken cancellationToken)
        {
            logger.LogDebug("Validating product creation request.");
            var result = await validator.ValidateAsync(request, cancellationToken);
            if (!result.IsValid)
            {
                logger.LogWarning("Product creation failed validation with {ErrorCount} errors.", result.Errors.Count);
                foreach (var error in result.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                return ValidationProblem(ModelState);
            }

            var key = ProductService.Create(request.Name, request.Description, request.Price,
                request.DiscountPrice, request.CategoryId, request.BrandId, request.IsActive);
            logger.LogInformation("Created product {ProductId}.", key);
            return Ok(key);
        }
        [HttpPut]
        [Route("Update")]
        public IActionResult Update(Guid Id ,string name, string description, int price, int discountprice
            , Guid categoryid, Guid brandid, bool isactive)
        {
            ProductService.Update(Id,name, description, price, discountprice, categoryid, brandid, isactive);
            return Ok(true);
        }
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(Guid Id)
        {
            ProductService.Delete(Id);
            return Ok(true);
        }
        [HttpGet]
        [Route("Get")]
        public IActionResult Get(Guid Id)
        {
            var read = ProductService.Get(Id);
            return Ok(read);
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GETAll()
        {
            var readall = ProductService.GetAll();
            return Ok(readall);
        }

        [HttpGet]
        [Route("GetSpecialOffer")]
        public IActionResult GetSpecialOffer(Guid Id)
        {
            var read = ProductService.GetSpecialOffer(Id);
            return Ok(read);
        }

        [HttpGet]
        [Route("GetAllSpecialOffer")]
        public IActionResult GetAllSpecialOffer()
        {
            var readall = ProductService.GetAllSpecialOffers();
            return Ok(readall);
        }

        [HttpGet]
        [Route("GetLatestProduct")]
        public IActionResult GetLatestProduct(Guid Id)
        {
            var read = ProductService.GetLatestProduct(Id);
            return Ok(read);
        }

        [HttpGet]
        [Route("GetAllLatestProducts")]
        public IActionResult GetAllLatestProducts()
        {
            var readall = ProductService.GetAllLatestProducts();
            return Ok(readall);
        }
        [HttpGet]
        [Route("GetNewestProduct")]
        public IActionResult GetNewestProduct(Guid Id)
        {
            var read = ProductService.GetNewestProduct(Id);
            return Ok(read);
        }

        [HttpGet]
        [Route("GetAllNewProducts")]
        public IActionResult GetAllNewProducts()
        {
            var readall = ProductService.GetAllNewProducts();
            return Ok(readall);
        }

        [HttpGet]
        [Route("GetAllBestSellingProducts")]
        public IActionResult GetAllBestSellingProducts()
        {
            var readall = ProductService.GetAllBestSellingProducts();
            return Ok(readall);
        }
    }
}
