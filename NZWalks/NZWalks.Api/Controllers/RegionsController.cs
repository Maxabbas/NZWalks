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
            var regionsDTO = _mapper.Map<List<Models.DTO.Region>>(regions);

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
        public async Task<IActionResult> AddRegionAsync(Models.DTO.AddRegionRequst addRegionRequst)
        {
            //if(!ValidateAddRegionAsync(addRegionRequst))
            //{
            //    return BadRequest(ModelState);
            //}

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
            return CreatedAtAction(nameof(GetRegionsAsync), new { id = regionDTO.Id }, regionDTO);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteRegionAsync(Guid id)
        {
            //get region from database
            var region = await _region.DeleteAsync(id);
            //if null notfound
            if (region == null)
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
        public async Task<IActionResult> UpdateRegionAsync([FromRoute] Guid id, [FromBody] UpdateRegionRequst updateRegionRequst)
        {
            //if(!ValidateUpdateRegionAsync(updateRegionRequst))
            //{
            //    return BadRequest(ModelState);
            //}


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
            region = await _region.UpdateAsync(id, region);

            if (region == null) { return NotFound(); }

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

        #region prived mothed
        private bool ValidateAddRegionAsync(Models.DTO.AddRegionRequst addRegionRequst)
        {
            if(addRegionRequst==null)
            {
                ModelState.AddModelError(nameof(addRegionRequst),
                                         $"Add Region Data Is Required");
                return false;
            }
            if (string.IsNullOrEmpty(addRegionRequst.Code))
            {
                
                    ModelState.AddModelError(nameof(addRegionRequst.Code),
                                          $"{nameof(addRegionRequst.Code)} cannot be null or Empty or white space.");
                
            }
            if (string.IsNullOrEmpty(addRegionRequst.Name))
            {
                
                    ModelState.AddModelError(nameof(addRegionRequst.Name),
                                          $"{nameof(addRegionRequst.Name)} cannot be null or Empty or white space.");
                
            }
            if (addRegionRequst.Area<=0)
            {
                
                    ModelState.AddModelError(nameof(addRegionRequst.Area),
                                          $"{nameof(addRegionRequst.Area)} cannot be less than or equal to zero");
                
            }
            if (addRegionRequst.Lat <= 0)
            {
                
                    ModelState.AddModelError(nameof(addRegionRequst.Lat),
                                          $"{nameof(addRegionRequst.Lat)} cannot be less than or equal to zero");
                
            }
            if (addRegionRequst.Long <= 0)
            {
                
                    ModelState.AddModelError(nameof(addRegionRequst.Long),
                                          $"{nameof(addRegionRequst.Long)} cannot be less than or equal to zero.");
                
            }
            if (addRegionRequst.Population < 0)
            {
                
                    ModelState.AddModelError(nameof(addRegionRequst.Population),
                                          $"{nameof(addRegionRequst.Population)} cannot be less than  zero.");
                
            }

            if(ModelState.ErrorCount>0)
            {
                return false;
            }
           return true;
        }

        private bool ValidateUpdateRegionAsync(Models.DTO.UpdateRegionRequst updateRegionRequst)
        {
            if (updateRegionRequst == null)
            {
                ModelState.AddModelError(nameof(updateRegionRequst),
                                         $"Add Region Data Is Required");
                return false;
            }
            if (string.IsNullOrEmpty(updateRegionRequst.Code))
            {

                ModelState.AddModelError(nameof(updateRegionRequst.Code),
                                      $"{nameof(updateRegionRequst.Code)} cannot be null or Empty or white space.");

            }
            if (string.IsNullOrEmpty(updateRegionRequst.Code))
            {

                ModelState.AddModelError(nameof(updateRegionRequst.Name),
                                      $"{nameof(updateRegionRequst.Name)} cannot be null or Empty or white space.");

            }
            if (updateRegionRequst.Area <= 0)
            {

                ModelState.AddModelError(nameof(updateRegionRequst.Area),
                                      $"{nameof(updateRegionRequst.Area)} cannot be less than or equal to zero");

            }
            if (updateRegionRequst.Lat <= 0)
            {

                ModelState.AddModelError(nameof(updateRegionRequst.Lat),
                                      $"{nameof(updateRegionRequst.Lat)} cannot be less than or equal to zero");

            }
            if (updateRegionRequst.Long <= 0)
            {

                ModelState.AddModelError(nameof(updateRegionRequst.Long),
                                      $"{nameof(updateRegionRequst.Long)} cannot be less than or equal to zero.");

            }
            if (updateRegionRequst.Population < 0)
            {

                ModelState.AddModelError(nameof(updateRegionRequst.Population),
                                      $"{nameof(updateRegionRequst.Population)} cannot be less than  zero.");

            }

            if (ModelState.ErrorCount > 0)
            {
                return false;
            }
            return true;
        }
        #endregion
    }
}
