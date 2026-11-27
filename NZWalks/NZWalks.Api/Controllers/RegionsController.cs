using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.Api.Models.Domain;
using NZWalks.Api.Repositories;
using System.Threading.Tasks;

namespace NZWalks.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegionsController : Controller
    {
        private readonly IRegionRepository _region;
        private readonly IMapper _mapper;

        public RegionsController(IRegionRepository region, IMapper mapper)
        {
            _region = region;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRegions()
        {
            var regions = await _region.GetAllAsync();

            ////retren Dto Region
            //var regionsDTO=new List<Models.DTO.Region>();
            //regions.ToList().ForEach(region =>
            //{
            //    var regionDTO = new Models.DTO.Region()
            //    {
            //        Id = region.Id,
            //        Name = region.Name,
            //        Code = region.Code,
            //        Area = region.Area,
            //        Lat=region.Lat,
            //        Long=region.Long,
            //        Population=region.Population
            //    };
            //    regionsDTO.Add(regionDTO);
            //});
          var regionsDTO=_mapper.Map<List<Models.DTO.Region>>(regions);

            return Ok(regionsDTO);
        }
    }
}
