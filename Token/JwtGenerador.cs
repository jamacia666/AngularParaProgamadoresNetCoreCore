using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using NetKubernetes.Models;
using System.Text;
using Microsoft.Extensions.Configuration;   // ✅ IMPORTANTE

namespace NetKubernetes.Token
{
    public class JwtGenerador : IJwtGenerador
    {
        private readonly IConfiguration _config;

        // ✅ INYECCIÓN DE CONFIGURACIÓN
        public JwtGenerador(IConfiguration config)
        {
            _config = config;
        }

        public string CrearToken(Usuario usuario)
        {
            var claims = new List<Claim>{
                new Claim(JwtRegisteredClaimNames.NameId, usuario.UserName!),
                new Claim("userId", usuario.Id),
                new Claim("email", usuario.Email!)
            };

            // ✅ Ahora sí _config está disponible
            var secret = _config["Jwt:Key"];

            if (string.IsNullOrEmpty(secret))
                throw new Exception("La clave Jwt:Key no está configurada.");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var tokenDescripcion = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(30),
                SigningCredentials = credenciales,
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescripcion);
            return tokenHandler.WriteToken(token);
        }
    }
}