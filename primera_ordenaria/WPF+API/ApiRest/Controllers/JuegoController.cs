using ApiRest.Models.DTOs.JuegoDTO;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace ApiRest.Controllers
{

    [Authorize(Roles = "Angular_User")]
    [Route("api/juegos")]
        [ApiController]
        public class JuegoController : BaseController<JuegoEntity, JuegoDTO, CreateJuegoDTO>
        {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IJuegoRepository _juegoRepository;
        private readonly IUserRepository _userRepository;
        public JuegoController(IJuegoRepository juegoRepository, IUserRepository userRepository, IHttpContextAccessor httpContextAccessor,
                IMapper mapper, ILogger<JuegoController> logger)
                : base(juegoRepository, mapper, logger)
            {
            _juegoRepository = juegoRepository;
            _httpContextAccessor = httpContextAccessor;

        }

        
        
    }
}
