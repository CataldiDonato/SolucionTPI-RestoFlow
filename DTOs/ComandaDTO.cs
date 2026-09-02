using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{
    public class ComandaDTO
    {
        public int Id { get; set; }
        public int IdMesa { get; set; }
        public int IdMozo { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
    }

    public class CrearComandaDTO
    {
        public int IdMesa { get; set; }
        public int IdMozo { get; set; }
        public DateTime Fecha { get; set; }
    }
}
