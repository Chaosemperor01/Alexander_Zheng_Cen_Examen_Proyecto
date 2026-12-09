using System;
using System.Collections.Generic;
using System.Text;

namespace AppMAUIBlazor.Class.CLS
{
    public class ProyectoListCLS
    {
        public int IdProducto { get; set; }
        public string? Nombre { get; set; }
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}