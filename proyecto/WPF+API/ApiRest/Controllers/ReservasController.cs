using ApiRest.Models.DTOs.ReservaDTO;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiRest.Controllers
{


        [Route("api/[controller]")]
        [ApiController]
        public class ReservasController : BaseController<ReservaEntity, ReservaResponseDTO, CreateReservaDTO>
        {
            public ReservasController(IReservaRepository ReservaRepository,
                IMapper mapper, ILogger<ReservasController> logger)
                : base(ReservaRepository, mapper, logger)
            {

            }

        [Authorize(Roles = "admin,profesor")]
        public override Task<IActionResult> Create([FromBody] CreateReservaDTO createDto)
        {
            return base.Create(createDto);
        }
    }
    
}
