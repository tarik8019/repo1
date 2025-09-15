
using ApiRest.Models.DTOs.DiaNoLectivoDTO;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace ApiRest.Controllers
{
    


        [Route("api/[controller]")]
        [ApiController]
        public class DiaNoLectivoController : BaseController<DiaNoLectivoEntity, DiaNoLectivoResponseDTO, CreateDiaNoLectivoDTO>
        {
            public DiaNoLectivoController(IDiaNoLectivoRepository DiaNoLectivoRepository,
                IMapper mapper, ILogger<DiaNoLectivoController> logger)
                : base(DiaNoLectivoRepository, mapper, logger)
            {

            }
        }
    
}
