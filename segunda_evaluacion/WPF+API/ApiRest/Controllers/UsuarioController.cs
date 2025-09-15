using ApiRest.Models.DTOs.ProductoDTOs;
using ApiRest.Models.DTOs.UsuarioDTOs;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace ApiRest.Controllers
{

    [Authorize(Roles = "Angular_User")]
    [Route("api/usuarios")]
    [ApiController]
    public class UsuarioController : BaseController<UsuarioEntity, UsuarioDTO, CreateUsuarioDTO>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IUserRepository _userRepository;
        public UsuarioController(IUsuarioRepository usuarioRepository, IUserRepository userRepository, IHttpContextAccessor httpContextAccessor,
                IMapper mapper, ILogger<UsuarioController> logger)
                : base(usuarioRepository, mapper, logger)
        {
            _usuarioRepository = usuarioRepository;
            _httpContextAccessor = httpContextAccessor;

        }



    }
}
