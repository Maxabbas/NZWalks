using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.Api.Models.DTO;
using NZWalks.Api.Repositories;
using System.Threading.Tasks;

namespace NZWalks.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalksController : Controller
    {
        private readonly IWalkRepository _walk;
        private readonly IMapper _mapper;
        private readonly IRegionRepository _region;
        private readonly IWalkDifficultyRepository _wallDifficultyRepository;

        public WalksController(IWalkRepository walk, IMapper mapper, IRegionRepository region, IWalkDifficultyRepository wallDifficultyRepository)
        {
            _walk = walk;
            _mapper = mapper;
            _region = region;
            _wallDifficultyRepository = wallDifficultyRepository;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllWalksAsync()
        {
            var walk= await _walk.GetAllAsync();
            var walkDTO=_mapper.Map<List<Models.DTO.Walk>>(walk);

            return Ok(walkDTO);
        }


        [HttpGet]
        [Route("{id:guid}")]
        [ActionName("GetWalksAsync")]
        public async Task<IActionResult> GetWalksAsync(Guid id)
        {
            var walk = await _walk.GetAsync(id);
            if (walk == null)
            {
                return NotFound();
            }

            var walkDTO = _mapper.Map<Models.DTO.Walk>(walk);

            return Ok(walkDTO);
        }

        [HttpPost]
        public async Task<IActionResult> AddWalksAsync(Models.DTO.AddWalkRequst addWalkRequst)
        {
            if (!(await ValidateAddRegionAsync(addWalkRequst)))
            {
                return BadRequest(ModelState);
            }
            //Requst(DTO) to Domin model
            var walk = new Models.Domain.Walk()
            {
                Name= addWalkRequst.Name,
                Length=addWalkRequst.Length,
                RegionId=addWalkRequst.RegionId,
                WaikDifficultyId=addWalkRequst.WaikDifficultyId
                
            };

            //pass detals to Repostiroy

            await _walk.AddAsync(walk);

            //Convert Back to DTO
            var walkDTO = new Models.DTO.Walk()
            {
               Id=walk.Id,
               Name=walk.Name,
               Length=walk.Length,
               RegionId=walk.RegionId,
               WaikDifficultyId=walk.WaikDifficultyId
            };
            return CreatedAtAction(nameof(GetWalksAsync), new { id = walkDTO.Id }, walkDTO);
        }


        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteWalksAsync(Guid id)
        {
            //get walk from database
            var walk = await _walk.DeleteAsync(id);
            //if null notfound
            if (walk == null)
            {
                return NotFound();
            }
            //convert respon to dto

            //var walkDTO = new Models.DTO.Walk()
            //{
            //    Id = walk.Id,
            //    Name = walk.Name,
            //    Length = walk.Length,
            //    RegionId = walk.RegionId,
            //    WaikDifficultyId = walk.WaikDifficultyId,
            //};
            var walkDTO =_mapper.Map<Models.DTO.Walk>(walk);
            return Ok(walkDTO);
        }

        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateWalksAsync([FromRoute] Guid id, [FromBody] UpdateWalkRequst updateWalkRequst)
        {
            if(!(await ValidateUpdateWalksAsync(updateWalkRequst)))
            {
                return BadRequest(ModelState);
            }
            //Requst(DTO) to Domin model
            var walk = new Models.Domain.Walk()
            {
                Name = updateWalkRequst.Name,
                Length=updateWalkRequst.Length,
                RegionId=updateWalkRequst.RegionId,
                WaikDifficultyId=updateWalkRequst.WaikDifficultyId
            };
            //update region to Repo
            walk = await _walk.UpdateAsync(id, walk);

            if (walk == null) { return NotFound(); }

            //Convert Back to DTO
            var walkDTO = new Models.DTO.Walk()
            {
                Id = walk.Id,
                Name = walk.Name,
                Length = walk.Length,
                RegionId = walk.RegionId,
                WaikDifficultyId = walk.WaikDifficultyId,
            };

            return Ok(walkDTO);
        }

        #region private mothed
        private async Task<bool> ValidateAddRegionAsync(Models.DTO.AddWalkRequst addWalkRequst)
        {
            //if(addWalkRequst== null)
            //{
            //    ModelState.AddModelError(nameof(addWalkRequst), $"Add Walk data is Requst");
            //    return false;
            //}
            //if (string.IsNullOrEmpty(addWalkRequst.Name))
            //{
            //    ModelState.AddModelError(nameof(addWalkRequst.Name), $"{nameof(addWalkRequst.Name)}cannot be null or Empty or white space.");

            //}
            //if (addWalkRequst.Length <= 0)
            //{
            //    ModelState.AddModelError(nameof(addWalkRequst.Length),
            //                          $"{nameof(addWalkRequst.Length)} cannot be less than or equal to zero");
            //}
            if (await _region.GetAsyc(addWalkRequst.RegionId) == null)
            {
                ModelState.AddModelError(nameof(addWalkRequst.RegionId),
                                      $"{nameof(addWalkRequst.RegionId)} Is Invalid");
            }
            if (await _wallDifficultyRepository.GetAsync(addWalkRequst.WaikDifficultyId) == null)
            {
                ModelState.AddModelError(nameof(addWalkRequst.WaikDifficultyId),
                                      $"{nameof(addWalkRequst.WaikDifficultyId)} Is Invalid");
            }
            if (ModelState.ErrorCount > 0)
            {
                return false;
            }
            return true;
        }



        private async Task<bool> ValidateUpdateWalksAsync(Models.DTO.UpdateWalkRequst updateWalkRequst )
        {
            //if (updateWalkRequst == null)
            //{
            //    ModelState.AddModelError(nameof(updateWalkRequst), $"Add Walk data is Requst");
            //    return false;
            //}
            //if (string.IsNullOrEmpty(updateWalkRequst.Name))
            //{
            //    ModelState.AddModelError(nameof(updateWalkRequst.Name), $"{nameof(updateWalkRequst.Name)}cannot be null or Empty or white space.");

            //}
            //if (updateWalkRequst.Length <= 0)
            //{
            //    ModelState.AddModelError(nameof(updateWalkRequst.Length),
            //                          $"{nameof(updateWalkRequst.Length)} cannot be less than or equal to zero");
            //}
            if (await _region.GetAsyc(updateWalkRequst.RegionId) == null)
            {
                ModelState.AddModelError(nameof(updateWalkRequst.RegionId),
                                      $"{nameof(updateWalkRequst.RegionId)} Is Invalid");
            }
            if (await _wallDifficultyRepository.GetAsync(updateWalkRequst.WaikDifficultyId) == null)
            {
                ModelState.AddModelError(nameof(updateWalkRequst.WaikDifficultyId),
                                      $"{nameof(updateWalkRequst.WaikDifficultyId)} Is Invalid");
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
