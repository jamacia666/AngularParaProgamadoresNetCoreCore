using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using NetKubernetes.Data.Inmuebles;
using AutoMapper;
using NetKubernetes.Dtos.InmuebleDtos;
using NetKubernetes.Middleware;
using System.Net;
using NetKubernetes.Models;

namespace NetKubernetes.Controllers
{
   
    [Route("api/[controller]")]
    [ApiController]
    public class InmuebleController : ControllerBase
    {
        private readonly ILogger<InmuebleController> _logger;
        private readonly IInmuebleRepository _repository;
        private IMapper _mapper;

        public InmuebleController(ILogger<InmuebleController> logger,
                                IInmuebleRepository repository,
                                IMapper mapper)
        {
            _logger = logger;
            _repository = repository;
            _mapper = mapper;
            

        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InmuebleResponseDto>>> GetInmuebles()
        {
            var inmuebles =  await _repository.GetAllInmuebles();
            
            return Ok(_mapper.Map<IEnumerable<InmuebleResponseDto>>(inmuebles));
            
        }
       
        [HttpGet("{id}", Name = "GetInmuebleById")]
        public async Task<ActionResult<InmuebleResponseDto>> GetInmuebleById(int id)
        {
            var inmueble = await _repository.GetInmuebleById(id);
            if (inmueble is null)
            {
                throw new MiddlewareException(HttpStatusCode.NotFound, "No se encontró el inmueble con este id {id}");
            }
            return Ok(_mapper.Map<InmuebleResponseDto>(inmueble));
            
        } 
        [HttpPost]
        public async Task<ActionResult<InmuebleResponseDto>> CreateInmueble([FromBody] InmuebleRequestDtos inmueble)
                {
            var inmuebleModel = _mapper.Map<Inmueble>(inmueble);
            await _repository.CreateInmueble(inmuebleModel);
            await _repository.SaveChanges();
            var inmuebleResponse = _mapper.Map<InmuebleResponseDto>(inmuebleModel);


            return CreatedAtRoute(nameof(GetInmuebleById),new { Id = inmuebleResponse.Id },inmuebleResponse);

        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteInmueble(int id)
        {
            // var inmueble = _repository.GetInmuebleById(id);
            // if (inmueble == null)
            // {
            //     throw new MiddlewareException(HttpStatusCode.NotFound, "No se encontró el inmueble con este id {id}", 404);
            // }
            await _repository.DeleteInmueble(id);
            await _repository.SaveChanges();
            return Ok();
        }
    }
}