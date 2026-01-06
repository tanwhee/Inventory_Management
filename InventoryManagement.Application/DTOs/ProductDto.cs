using System;
using System.Collections.Generic;
using System.Text;

namespace InventoryManagement.Application.DTOs
{
    public class ProductDto
    {
        public int ProductId {  get; set; }
        public string Name {  get; set; }
        public string Category {  get; set; }
        public decimal Price { get; set; }
        public int Quantity {  get; set; }
    }
}
