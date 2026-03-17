using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NetKubernetes.Models;

namespace NetKubernetes.Data.Inmuebles
{
    public interface IInmuebleRepository
    {
        Task<bool> SaveChanges();
        Task<IEnumerable<Inmueble>> GetAllInmuebles();

        Task<Inmueble> GetInmuebleById(int id);

        Task CreateInmueble(Inmueble inmueble);

        Task DeleteInmueble(int  id);

    }
}