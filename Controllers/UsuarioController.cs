using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NetKubernetes.Data.Usuarios;
using NetKubernetes.Dtos.UsuarioDtos;
using Microsoft.AspNetCore.Authorization;


namespace NetKubernetes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly ILogger<UsuarioController> _logger;
        private readonly IUsuarioRepository _repository;

        public UsuarioController(IUsuarioRepository repository, 
                                 ILogger<UsuarioController> logger)
        {
            _logger = logger;
            _repository = repository;
        }

        [AllowAnonymous]
        [HttpPost("login")  ]  
        public async Task<UsuarioResponseDto> Login(
            [FromBody] UsuarioLoginRequestDtos request
        )
        {
            return await _repository.Login(request);
        }

        [AllowAnonymous]
        [HttpPost("registrar")  ]  
        public async Task<UsuarioResponseDto> registrar(
            [FromBody] UsuarioRegistroRequestDto request
        )
        {
            return await _repository.RegistroUsuario(request);
        }
        
      
        [HttpGet ]  
        public async Task<UsuarioResponseDto> DevolverUsuario()
        {
            return await _repository.GetUsuario();
        }
    }
}