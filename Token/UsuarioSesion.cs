using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;


namespace NetKubernetes.Token
{
    
    public class UsuarioSesion: IUsuarioSesion
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
    public UsuarioSesion(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor= httpContextAccessor;
    }
      public string ObtenerUsuarioSesion()
        {
            var userName = _httpContextAccessor.HttpContext!.User?.Claims
            .FirstOrDefault(x=> x.Type== ClaimTypes.NameIdentifier)?.Value;
            return userName!;
        } 
    }
}