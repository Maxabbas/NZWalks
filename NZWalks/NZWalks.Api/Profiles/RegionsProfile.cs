using AutoMapper;

namespace NZWalks.Api.Profiles
{
    public class RegionsProfile :Profile
    {
        public RegionsProfile()
        {
            CreateMap<Models.Domain.Region,Models.DTO.Region>().ReverseMap();
            CreateMap<Models.Domain.Walk, Models.DTO.Walk>().ReverseMap();
            CreateMap<Models.Domain.WaikDifficulty, Models.DTO.WaikDifficulty>().ReverseMap();

        }
    }
}
