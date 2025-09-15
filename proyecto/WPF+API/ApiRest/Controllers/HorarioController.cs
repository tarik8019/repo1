
using ApiRest.Models.DTOs.HorarioDTO;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiRest.Controllers
{


        [Route("api/[controller]")]
        [ApiController]
        public class HorarioController : BaseController<HorarioEntity, HorarioResponseDTO, CreateHorarioDTO>
        {
            public HorarioController(IHorarioRepository HorarioRepository,
                IMapper mapper, ILogger<HorarioController> logger)
                : base(HorarioRepository, mapper, logger)
            {

            }
        }
    
}
