using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductosApi.Domain.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Status { get; set; } // 0 = Inactive, 1 = Active
        public int Stock { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        // Nuevo: descuento en porcentaje
        [NotMapped]
        public decimal Discount { get; set; }

        // Calcula el precio final aplicando el descuento
        [NotMapped]
        public decimal FinalPrice => Price - (Price * (Discount / 100));

        // Devuelve el nombre del estado desde el valor numérico
        [NotMapped]
        public string StatusName => Status == 1 ? "Active" : "Inactive";

        // Validación básica
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Name) && Price > 0;
        }
    }
}
