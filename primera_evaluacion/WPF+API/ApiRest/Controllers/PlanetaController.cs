using ApiRest.Models.DTOs.PedidoDTOs;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiRest.Controllers
{

    [AllowAnonymous]
    [Route("api/planetas")]
    [ApiController]
    public class PlanetaController : BaseController<PlanetaEntity, PlanetaDTO, CreatePlanetaDTO>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPlanetaRepository _planetaRepository;
        private readonly IUserRepository _userRepository;
        public PlanetaController(IPlanetaRepository planetaRepository, IUserRepository userRepository, IHttpContextAccessor httpContextAccessor,
                IMapper mapper, ILogger<PlanetaController> logger)
                : base(planetaRepository, mapper, logger)
        {
            _planetaRepository = planetaRepository;
            _httpContextAccessor = httpContextAccessor;

        }  

    }
}
