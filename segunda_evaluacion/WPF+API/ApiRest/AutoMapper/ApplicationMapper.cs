using ApiRest.Models.DTOs.UserDto;
using AutoMapper;
using ApiRest.Models.Entity;
using ApiRest.Models.DTOs.PedidoDTOs;
using ApiRest.Models.DTOs.ProductoDTOs;
using ApiRest.Models.DTOs.UsuarioDTOs;


namespace ApiRest.AutoMapper
{
    public class ApplicationMapper : Profile
    {
        public ApplicationMapper()
        {
            CreateMap<PedidoEntity, PedidoDTO>().ReverseMap();
            CreateMap<CreatePedidoDTO, PedidoEntity>().ReverseMap();

            CreateMap<ProductoEntity, ProductoDTO>().ReverseMap();
            CreateMap<CreateProductoDTO, ProductoEntity>().ReverseMap();

            CreateMap<UsuarioEntity, UsuarioDTO>().ReverseMap();
            CreateMap<CreateUsuarioDTO, UsuarioEntity>().ReverseMap();


            CreateMap<AppUser, UserDto>().ReverseMap();
        }
    }
}
