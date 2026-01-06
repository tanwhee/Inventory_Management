using System;

using System.Collections.Generic;

using InventoryManagement.Application.DTOs;

using InventoryManagement.Application.Interfaces;

using InventoryManagement.Domain.Entities;

using InventoryManagement.Domain.Interfaces;

namespace InventoryManagement.Application.Services

{

    public class ProductService : IProductService

    {

        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)

        {

            _productRepository = productRepository;

        }

        public void AddProduct(CreateProductDto dto)

        {

            if (string.IsNullOrWhiteSpace(dto.Name))

                throw new Exception("Product name is required");

            if (dto.Price <= 0)

                throw new Exception("Price must be greater than zero");

            if (dto.Quantity < 0)

                throw new Exception("Quantity cannot be negative");

            var product = new Product

            {

                Name = dto.Name,

                Category = dto.Category,

                Price = dto.Price,

                Quantity = dto.Quantity,

                IsActive = true,

                CreatedDate = DateTime.Now

            };

            _productRepository.AddProduct(product);

        }

        public void UpdateProduct(int id, UpdateProductDto dto)

        {

            var product = _productRepository.GetProductById(id);

            if (product == null)

                throw new Exception("Product not found");

            product.Name = dto.Name;

            product.Category = dto.Category;

            product.Price = dto.Price;

            product.Quantity = dto.Quantity;

            _productRepository.UpdateProduct(product);

        }

        public void DeleteProduct(int id)

        {

            _productRepository.DeleteProduct(id);

        }

        public ProductDto GetProductById(int id)

        {

            var product = _productRepository.GetProductById(id);

            if (product == null)

                return null;

            return new ProductDto

            {

                ProductId = product.ProductId,

                Name = product.Name,

                Category = product.Category,

                Price = product.Price,

                Quantity = product.Quantity

            };

        }

        public List<ProductDto> GetAllProducts()

        {

            var products = _productRepository.GetAllProducts();

            var result = new List<ProductDto>();

            foreach (var product in products)

            {

                result.Add(new ProductDto

                {

                    ProductId = product.ProductId,

                    Name = product.Name,

                    Category = product.Category,

                    Price = product.Price,

                    Quantity = product.Quantity

                });

            }

            return result;

        }

        public List<ProductDto> SearchProducts(string name, string category)

        {

            var products = _productRepository.SearchProducts(name, category);

            var result = new List<ProductDto>();

            foreach (var product in products)

            {

                result.Add(new ProductDto

                {

                    ProductId = product.ProductId,

                    Name = product.Name,

                    Category = product.Category,

                    Price = product.Price,

                    Quantity = product.Quantity

                });

            }

            return result;

        }

    }

}

