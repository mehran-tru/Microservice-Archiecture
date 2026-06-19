using AutoMapper;
using PlaformSerice.Dtos;
using PlaformSerice.Models;
using PlaformService.Dtos;

namespace platformService.Profiles
{
    public class PlatformsProfile : Profile
    {
        public PlatformsProfile()
        {
            CreateMap<Platform, PlatFormReadDto>();
            CreateMap<PlatFormCreateDto, Platform>();
        }
    }
}
    