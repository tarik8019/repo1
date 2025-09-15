using ApiRest.Models.DTOs.ProductoDTOs;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace ApiRest.Controllers
{

    [Authorize(Roles = "WPF_User")]
    [Route("api/productos")]
    [ApiController]
    public class ProductoController : BaseController<ProductoEntity, ProductoDTO, CreateProductoDTO>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IProductoRepository _productoRepository;
        private readonly IUserRepository _userRepository;
        public ProductoController(IProductoRepository productoRepository, IUserRepository userRepository, IHttpContextAccessor httpContextAccessor,
                IMapper mapper, ILogger<ProductoController> logger)
                : base(productoRepository, mapper, logger)
        {
            _productoRepository = productoRepository;
            _httpContextAccessor = httpContextAccessor;

        }



    }
}
