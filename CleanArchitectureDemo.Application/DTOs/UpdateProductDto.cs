using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitectureDemo.Application.DTOs
{
    public class UpdateProductDto
    {
        public string Name { get; set; } = "";

        public decimal Price { get; set; }
    }
}
