using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NetKubernetes.Dtos.UsuarioDtos
{
    public class UsuarioLoginRequestDtos
    {
        public string? Email { get; set; }
        public string? Password {get;set;}
    }
}