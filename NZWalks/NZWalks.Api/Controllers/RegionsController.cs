using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.Api.Models.Domain;
using NZWalks.Api.Models.DTO;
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
        public async Task<IActionResult> GetAllRegionsAsync()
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

        [HttpGet]
        [Route("{id:guid}")]
        [ActionName("GetRegionsAsync")]
        public async Task<IActionResult> GetRegionsAsync(Guid id)
        {
            var region = await _region.GetAsyc(id);
            if (region == null)
            { 
                return NotFound(); 
            }

            var regionDTO = _mapper.Map<Models.DTO.Region>(region);

            return Ok(regionDTO);
        }

        [HttpPost]
        public async Task<IActionResult>AddRegionAsync(Models.DTO.AddRegionRequst addRegionRequst)
        {
            //Requst(DTO) to Domin model
            var region = new Models.Domain.Region()
            {
                Code = addRegionRequst.Code,
                Area = addRegionRequst.Area,
                Lat = addRegionRequst.Lat,
                Long = addRegionRequst.Long,
                Name = addRegionRequst.Name,
                Population = addRegionRequst.Population

            };

            //pass detals to Repostiroy

            await _region.AddAsync(region);

            //Convert Back to DTO
            var regionDTO = new Models.DTO.Region()
            {
                Id = region.Id,
                Code = region.Code,
                Area = region.Area,
                Lat = region.Lat,
                Long = region.Long,
                Name = region.Name,
                Population = region.Population
            };
            return CreatedAtAction(nameof(GetRegionsAsync),new {id=regionDTO.Id},regionDTO);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteRegionAsync(Guid id)
        {
            //get region from database
            var region = await _region.DeleteAsync(id);
            //if null notfound
            if(region == null)
            {
                return NotFound();
            }
            //convert respon to dto
            var regionDTO = new Models.DTO.Region()
            {
                Id = region.Id,
                Code = region.Code,
                Area = region.Area,
                Lat = region.Lat,
                Long = region.Long,
                Name = region.Name,
                Population = region.Population
            };
            return Ok(regionDTO);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateRegionAsync([FromRoute] Guid id,[FromBody] UpdateRegionRequst updateRegionRequst)
        {
            //Requst(DTO) to Domin model
            var region = new Models.Domain.Region()
            {
                Code = updateRegionRequst.Code,
                Area = updateRegionRequst.Area,
                Lat = updateRegionRequst.Lat,
                Long = updateRegionRequst.Long,
                Name = updateRegionRequst.Name,
                Population = updateRegionRequst.Population

               
            };
            //update region to Repo
           region=await _region.UpdateAsync(id,region);
            
            if( region == null) { return NotFound(); }

            //Convert Back to DTO
            var regionDTO = new Models.DTO.Region()
            {
                Id = region.Id,
                Code = region.Code,
                Area = region.Area,
                Lat = region.Lat,
                Long = region.Long,
                Name = region.Name,
                Population = region.Population
            };

            return Ok(regionDTO);
        }
    }
}
