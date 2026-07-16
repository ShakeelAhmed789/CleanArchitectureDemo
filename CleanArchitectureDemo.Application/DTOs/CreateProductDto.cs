using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitectureDemo.Application.DTOs
{
    public class CreateProductDto
    {
        public string Name { get; set; } = "";

        public decimal Price { get; set; }

    }
}
