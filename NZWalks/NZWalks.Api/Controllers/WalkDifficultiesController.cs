using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.Api.Models.DTO;
using NZWalks.Api.Repositories;

namespace NZWalks.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalkDifficultiesController : Controller
    {
        private readonly IWalkDifficultyRepository _walkDifficulty;
        private readonly IMapper _mapper;

        public WalkDifficultiesController(IWalkDifficultyRepository walkDifficulty, IMapper mapper)
        {
            _walkDifficulty = walkDifficulty;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllWalkDifficultyAsync()
        {
            var walkDifficultyDomin=await _walkDifficulty.GetAllAsync();
            var walkDifficultyDTO = _mapper.Map<List<Models.DTO.WalkDifficulty>>(walkDifficultyDomin);
            return Ok(walkDifficultyDTO);
        }

        [HttpGet]
        [Route("{id:guid}")]
        [ActionName("GetWalkDifficultyAsync")]
        public async Task<IActionResult> GetWalkDifficultyAsync(Guid id)
        {
            var walkDifficultyDomin = await _walkDifficulty.GetAsync(id);
            if(walkDifficultyDomin == null) 
            { 
                return NotFound(); 
            }
            var walkDifficultyDTO = _mapper.Map<Models.DTO.WalkDifficulty>(walkDifficultyDomin);
            return Ok(walkDifficultyDTO);

        }


        [HttpDelete]
        [Route("{id:guid}")]
        public async Task<IActionResult> DeleteWalkDifficultyAsync(Guid id)
        {
            //get walk from database
            var walkDifficultyDomin = await _walkDifficulty.DeleteAsync(id);
            //if null notfound
            if (walkDifficultyDomin == null)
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
            var walkDTO = _mapper.Map<Models.DTO.WalkDifficulty>(walkDifficultyDomin);
            return Ok(walkDTO);
        }


        [HttpPost]
        public async Task<IActionResult> AddWalkDifficultyAsync(Models.DTO.AddWalkDifficultyRequst addWalkDifficultyRequst)
        {
            //Requst(DTO) to Domin model
            var walkDifficulty = new Models.Domain.WalkDifficulty()
            {
                Code= addWalkDifficultyRequst.Code
            };

            //pass detals to Repostiroy

            await _walkDifficulty.AddAsync(walkDifficulty);

            //Convert Back to DTO
            var walkDifficultyDTO = new Models.DTO.WalkDifficulty()
            {
                Id = walkDifficulty.Id,
                Code= addWalkDifficultyRequst.Code
            };
            return CreatedAtAction(nameof(GetWalkDifficultyAsync), new { id = walkDifficulty.Id }, walkDifficultyDTO);
        }


        [HttpPut]
        [Route("{id:guid}")]
        public async Task<IActionResult> UpdateWalkDifficultyAsync([FromRoute] Guid id, [FromBody] UpdateWalkDifficultyRequst updateWalkDifficultyRequst)
        {
            //Requst(DTO) to Domin model
            var walkDifficulty = new Models.Domain.WalkDifficulty()
            {
                Code = updateWalkDifficultyRequst.Code,
            };
            //update region to Repo
            walkDifficulty = await _walkDifficulty.UpdateAsync(id, walkDifficulty);

            if (walkDifficulty == null) { return NotFound(); }

            //Convert Back to DTO
            var walkDifficultyDTO = new Models.DTO.WalkDifficulty()
            {
                Id = walkDifficulty.Id,
                Code = walkDifficulty.Code
            };

            return Ok(walkDifficultyDTO);
        }
    }
}
