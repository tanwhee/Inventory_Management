using InventoryManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryManagement.Domain.Interfaces
{
    public interface IProductRepository
    {
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int  productId);
        Product GetProductById(int productId);
        List<Product> GetAllProducts();
        List<Product> SearchProducts(string name, string category);
    }
}
