using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class ProductoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty; // Ahora sí es string
        public decimal PrecioActual { get; set; } // Decimal para dinero
    }

    public class CrearProductoDTO
    {
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public decimal PrecioInicial { get; set; }
        public decimal PrecioActual { get; set; } // Por si algún formulario viejo todavía lo llama así
    }
}