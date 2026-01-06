using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Interfaces;
using Serilog;

namespace InventoryManagement.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void AddProduct(Product product)
        {
            const string query = @"INSERT INTO Products
                (Name, Category, Price, Quantity, IsActive, CreatedDate)
                VALUES (@Name, @Category, @Price, @Quantity, @IsActive, @CreatedDate)";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Category", product.Category);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);
            command.Parameters.AddWithValue("@IsActive", product.IsActive);
            command.Parameters.AddWithValue("@CreatedDate", product.CreatedDate);

            connection.Open();
            command.ExecuteNonQuery();

            Log.Information("Product added: {ProductName}", product.Name);
        }

        public void UpdateProduct(Product product)
        {
            const string query = @"UPDATE Products SET
                Name = @Name,
                Category = @Category,
                Price = @Price,
                Quantity = @Quantity
                WHERE ProductId = @ProductId AND IsActive = 1";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductId", product.ProductId);
            command.Parameters.AddWithValue("@Name", product.Name);
            command.Parameters.AddWithValue("@Category", product.Category);
            command.Parameters.AddWithValue("@Price", product.Price);
            command.Parameters.AddWithValue("@Quantity", product.Quantity);

            connection.Open();
            command.ExecuteNonQuery();

            Log.Information("Product updated: {ProductId}", product.ProductId);
        }

        public void DeleteProduct(int productId)
        {
            const string query = @"UPDATE Products
                SET IsActive = 0
                WHERE ProductId = @ProductId";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductId", productId);

            connection.Open();
            command.ExecuteNonQuery();

            Log.Information("Product soft-deleted: {ProductId}", productId);
        }

        public Product GetProductById(int productId)
        {
            const string query = @"SELECT * FROM Products
                WHERE ProductId = @ProductId AND IsActive = 1";

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ProductId", productId);

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
                return null;

            return MapProduct(reader);
        }

        public List<Product> GetAllProducts()
        {
            const string query = @"SELECT * FROM Products WHERE IsActive = 1";
            var products = new List<Product>();

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                products.Add(MapProduct(reader));
            }

            return products;
        }

        public List<Product> SearchProducts(string name, string category)
        {
            const string query = @"SELECT * FROM Products
                WHERE IsActive = 1
                AND (@Name IS NULL OR Name LIKE '%' + @Name + '%')
                AND (@Category IS NULL OR Category LIKE '%' + @Category + '%')";

            var products = new List<Product>();

            using SqlConnection connection = new SqlConnection(_connectionString);
            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", (object)name ?? DBNull.Value);
            command.Parameters.AddWithValue("@Category", (object)category ?? DBNull.Value);

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                products.Add(MapProduct(reader));
            }

            Log.Information("Product search executed");

            return products;
        }

        private Product MapProduct(SqlDataReader reader)
        {
            return new Product
            {
                ProductId = Convert.ToInt32(reader["ProductId"]),
                Name = reader["Name"].ToString(),
                Category = reader["Category"].ToString(),
                Price = Convert.ToDecimal(reader["Price"]),
                Quantity = Convert.ToInt32(reader["Quantity"]),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
            };
        }
    }
}
