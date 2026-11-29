using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.Api.Models.DTO;
using NZWalks.Api.Repositories;

namespace NZWalks.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalksController : Controller
    {
        private readonly IWalkRepository _walk;
        private readonly IMapper _mapper;

        public WalksController(IWalkRepository walk, IMapper mapper)
        {
            _walk = walk;
            _mapper = mapper;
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
    }
}
