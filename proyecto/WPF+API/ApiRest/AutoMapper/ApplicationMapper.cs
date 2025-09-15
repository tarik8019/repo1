using ApiRest.Models.DTOs.UserDto;
using AutoMapper;
using ApiRest.Models.Entity;
using ApiRest.Models.DTOs.ReservaDTO;
using ApiRest.Models.DTOs.HorarioDTO;
using ApiRest.Models.DTOs.DiaNoLectivoDTO;

namespace ApiRest.AutoMapper
{
    public class ApplicationMapper : Profile
    {
        public ApplicationMapper()
        {
            CreateMap<ReservaEntity, ReservaResponseDTO>().ReverseMap();
            CreateMap<CreateReservaDTO, ReservaEntity>().ReverseMap();
        

            CreateMap<HorarioEntity, HorarioResponseDTO>().ReverseMap();
            CreateMap<CreateHorarioDTO, HorarioEntity>().ReverseMap();

            CreateMap<DiaNoLectivoEntity, DiaNoLectivoResponseDTO>().ReverseMap();
            CreateMap<CreateDiaNoLectivoDTO, DiaNoLectivoEntity>().ReverseMap();

            CreateMap<AppUser, UserDTO>().ReverseMap();
        }
    }
}
