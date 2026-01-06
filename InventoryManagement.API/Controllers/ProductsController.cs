using Microsoft.AspNetCore.Mvc;

using InventoryManagement.Application.Interfaces;

using InventoryManagement.Application.DTOs;

namespace InventoryManagement.API.Controllers

{

    [ApiController]

    [Route("api/[controller]")]

    public class ProductsController : ControllerBase

    {

        private readonly IProductService _productService;

        public ProductsController(IProductService productService)

        {

            _productService = productService;

        }

        [HttpPost]

        public IActionResult AddProduct(CreateProductDto dto)

        {

            _productService.AddProduct(dto);

            return Ok("Product added successfully");

        }

        [HttpGet]

        public IActionResult GetAllProducts()

        {

            return Ok(_productService.GetAllProducts());

        }

        [HttpGet("{id}")]

        public IActionResult GetProductById(int id)

        {

            var product = _productService.GetProductById(id);

            if (product == null)

                return NotFound("Product not found");

            return Ok(product);

        }

        [HttpPut("{id}")]

        public IActionResult UpdateProduct(int id, UpdateProductDto dto)

        {

            _productService.UpdateProduct(id, dto);

            return Ok("Product updated successfully");

        }

        [HttpDelete("{id}")]

        public IActionResult DeleteProduct(int id)

        {

            _productService.DeleteProduct(id);

            return Ok("Product deleted successfully");

        }

        [HttpGet("search")]

        public IActionResult SearchProducts(string name, string category)

        {

            return Ok(_productService.SearchProducts(name, category));

        }

    }

}
