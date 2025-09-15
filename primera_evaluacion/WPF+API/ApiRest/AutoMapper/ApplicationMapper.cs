using ApiRest.Models.DTOs.UserDto;
using AutoMapper;
using ApiRest.Models.Entity;
using ApiRest.Models.DTOs.PedidoDTOs;

namespace ApiRest.AutoMapper
{
    public class ApplicationMapper : Profile
    {
        public ApplicationMapper()
        {
            CreateMap<PlanetaEntity, PlanetaDTO>().ReverseMap();
            CreateMap<CreatePlanetaDTO, PlanetaEntity>().ReverseMap();

         


            CreateMap<AppUser, UserDto>().ReverseMap();
        }
    }
}
