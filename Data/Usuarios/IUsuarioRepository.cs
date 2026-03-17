using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NetKubernetes.Dtos.UsuarioDtos;
using NetKubernetes.Models;
using NetKubernetes.Token;

namespace NetKubernetes.Data.Usuarios
{
    public interface IUsuarioRepository
    {
        Task<UsuarioResponseDto>GetUsuario();
        Task<UsuarioResponseDto>Login(UsuarioLoginRequestDtos usuario);        

        Task<UsuarioResponseDto>RegistroUsuario(UsuarioRegistroRequestDto request);

    }
}