using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NetKubernetes.Models;
using NetKubernetes.Token;
using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using NetKubernetes.Middleware;
using Microsoft.EntityFrameworkCore;
using System.Net;
using NetKubernetes.Dtos.InmuebleDtos;






namespace NetKubernetes.Data.Inmuebles
{
    public class InmuebleRepository :IInmuebleRepository
    {
      
    private readonly AppDbContext _contexto;
    private readonly IUsuarioSesion _usuarioSesion;  

    private readonly UserManager<Usuario>  _userManager;

    public InmuebleRepository(AppDbContext contexto,IUsuarioSesion sesion, UserManager<Usuario> userManager)
    {
        _contexto= contexto;
        _usuarioSesion= sesion;
        _userManager= userManager;
    }




    public async Task<bool> SaveChanges()
    {
    return (await _contexto.SaveChangesAsync() >= 0);
    }

    public async Task<IEnumerable<Inmueble>> GetAllInmuebles()
    {
        return await _contexto.Inmuebles!.ToListAsync();
    }

    public async Task<Inmueble> GetInmuebleById(int id)
    {
        return await _contexto.Inmuebles!.FirstOrDefaultAsync(x=> x.Id==id)!;
    }

    public async Task CreateInmueble(Inmueble inmueble)
    {
      var usuario=  await _userManager.FindByNameAsync(_usuarioSesion.ObtenerUsuarioSesion());
      if (usuario is null)
        {
           throw new MiddlewareException(
            HttpStatusCode.Unauthorized,
           new { mensaje = "El usuario no es válido para hacer esta inserción" } 
           );
        }
        if (inmueble is null)
        {
            throw new MiddlewareException(
            HttpStatusCode.BadRequest,
            new { mensaje = "Los datos del inmueble son incorrectos" }
            );

        }
      inmueble.FechaCreacion= DateTime.Now;
      inmueble.UsuarioId = Guid.Parse(usuario!.Id);

      await _contexto.Inmuebles!.AddAsync(inmueble);
    }

    public async Task DeleteInmueble(int id)
    {
        var inmueble =  await _contexto.Inmuebles!
         .FirstOrDefaultAsync(x => x.Id== id);

         _contexto.Inmuebles!.Remove(inmueble!);
    } 
       

    }
}