using InventoryManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryManagement.Application.Interfaces
{
    public interface IProductService
    {
        void AddProduct(CreateProductDto dto);
        void UpdateProduct(int id, UpdateProductDto dto);
        void DeleteProduct(int id);
        ProductDto GetProductById(int id);
        List<ProductDto> GetAllProducts();
        List<ProductDto> SearchProducts(string name, string category);
    }
}
