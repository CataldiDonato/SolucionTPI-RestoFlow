using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs
{

        public class DetalleComandaDTO
        { 
            public int IdComanda { get; set; }
            public int IdProducto { get; set; }
            public int Cantidad { get; set; }
            public decimal Total { get; set; }

        }

        public class CrearDetallesComandaDTO
        {
            public int IdComanda { get; set; }
            public int IdProducto { get; set; }
            public int Cantidad { get; set; }

        }

    
}
