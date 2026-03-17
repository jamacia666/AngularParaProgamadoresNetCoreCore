using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NetKubernetes.Dtos.InmuebleDtos
{
    public class InmuebleResponseDto
    {
      public int Id { get; set; }
      public string? Nombre { get; set; } 
      public string? Direccion { get; set; }
      public decimal Precio { get; set; }
      public string? Picture { get; set; } 
      public DateTime? FechaCreacion { get; set; }
      
    }
}