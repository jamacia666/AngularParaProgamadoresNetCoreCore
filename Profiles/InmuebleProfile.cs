using AutoMapper;
using  NetKubernetes.Models;
using NetKubernetes.Dtos.InmuebleDtos;

namespace  NetKubernetes.Profiles
{
    public class InmuebleProfile : Profile
    {
        public InmuebleProfile()
        {
            CreateMap<Inmueble, InmuebleResponseDto>();
            CreateMap<InmuebleRequestDtos, Inmueble>();
            
        }
    }
}