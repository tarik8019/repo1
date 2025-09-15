using ApiRest.Models.DTOs.PedidoDTOs;
using ApiRest.Models.Entity;
using ApiRest.Repository.IRepository;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace ApiRest.Controllers
{

    [Authorize(Roles = "WPF_User")]
    [Route("api/pedidos")]
    [ApiController]
    public class PedidoController : BaseController<PedidoEntity, PedidoDTO, CreatePedidoDTO>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IUserRepository _userRepository;
        public PedidoController(IPedidoRepository pedidoRepository, IUserRepository userRepository, IHttpContextAccessor httpContextAccessor,
                IMapper mapper, ILogger<PedidoController> logger)
                : base(pedidoRepository, mapper, logger)
        {
            _pedidoRepository = pedidoRepository;
            _httpContextAccessor = httpContextAccessor;

        }


        [HttpPost]
        public override async Task<IActionResult> Create([FromBody] CreatePedidoDTO createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var pedido = new PedidoEntity
            {
                Fecha = createDto.Fecha,
                UsuarioId = createDto.UsuarioId,
            };
            var productos = await _pedidoRepository.GetProductosByIdsAsync(createDto.ProductoIds);

            if (productos == null || productos.Count == 0)
                return BadRequest("No se encontraron productos con los IDs indicados");

            pedido.Productos = productos;

            var result = await _pedidoRepository.CreateAsync(pedido);
            if (!result)
                return StatusCode(500, "Error al crear el pedido");

            var pedidoDto = _mapper.Map<PedidoDTO>(pedido);
            return CreatedAtRoute("Pedido_GetEntity", new { id = pedido.Id }, pedidoDto);
        }


        [HttpPut("{id:int}")]
        public override async Task<IActionResult> Update(int id, [FromBody] PedidoDTO dto)
        {
            try
            {
                if (!ModelState.IsValid) return BadRequest(ModelState);

                var pedidoExistente = await _pedidoRepository.GetAsync(id);
                if (pedidoExistente == null) return NotFound();

                // Actualizar campos simples
                pedidoExistente.Fecha = dto.Fecha;
                pedidoExistente.UsuarioId = dto.UsuarioId;

                // Obtener productos por IDs del DTO
                var productos = await _pedidoRepository.GetProductosByIdsAsync(dto.Productos.Select(p => p.Id).ToList());

                if (productos == null || productos.Count == 0)
                    return BadRequest("No se encontraron productos con los IDs indicados");

                pedidoExistente.Productos = productos;

                var resultado = await _pedidoRepository.UpdateAsync(pedidoExistente);

                if (!resultado)
                    return StatusCode(500, "Error al actualizar el pedido");

                var pedidoDto = _mapper.Map<PedidoDTO>(pedidoExistente);
                return Ok(pedidoDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating pedido");
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }


    }
}
