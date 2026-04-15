using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosApi.Application.DTOs
{
    public class ProductoDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Status { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        // Campos adicionales usados en el Query
        public string? StatusName { get; set; }
        public decimal FinalPrice { get; set; }
    }
}

