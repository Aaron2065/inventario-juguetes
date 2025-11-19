using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    // Modelo de producto donde utilizamos Data Annotations para las validaciones
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = null!;

        [MaxLength(100)]
        public string? Descripcion { get; set; }

        [Range(0, 100)]
        public int? RestriccionEdad { get; set; }

        [Required]
        [MaxLength(50)]
        public string Compania { get; set; } = null!;

        [Range(1.0, 1000.0)]
        [DataType(DataType.Currency)]
        public decimal Precio { get; set; }

        public string? Imagen { get; set; }
    }
}
