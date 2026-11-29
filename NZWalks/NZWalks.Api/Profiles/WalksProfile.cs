using AutoMapper;

namespace NZWalks.Api.Profiles
{
    public class WalksProfile : Profile
    {
        public WalksProfile()
        {
            CreateMap<Models.Domain.Walk, Models.DTO.Walk>().ReverseMap();
            CreateMap<Models.Domain.WaikDifficulty,Models.DTO.WaikDifficulty>().ReverseMap();
        }
    }
}
