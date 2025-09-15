
using ApiRest.Models.DTOs.UserDto;
using AutoMapper;
using ApiRest.Models.DTOs.JuegoDTO;
using ApiRest.Models.Entity;


namespace ApiRest.AutoMapper
{
    public class ApplicationMapper : Profile
    {
        public ApplicationMapper()
        {
            CreateMap<JuegoEntity, JuegoDTO>().ReverseMap();
            CreateMap<CreateJuegoDTO, JuegoEntity>().ReverseMap();


            CreateMap<AppUser, UserDto>().ReverseMap();
        }
    }
}
