using BackendApi.Data;
using BackendApi.DTOs;
using BackendApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;

namespace BackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BoxesController : ControllerBase
    {
        private readonly BoxRepository repository;
        private readonly IMapper mapper;

        public BoxesController(BoxRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "User, Admin")]
        [ProducesResponseType(typeof(BoxDTO), 200)]
        public async Task<IActionResult> GetAll()
        {
            var boxes = await this.repository.GetAllBoxesAsync();
            return Ok(boxes);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "User, Admin")]
        [ProducesResponseType(typeof(BoxDTO), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var box = await this.repository.GetBoxByIdAsync(id);

            if (box == null)
            {
                return NotFound("Box with this ID not found.");
            }

            return Ok(box);

        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(BoxCreateDTO), 200)]
        public async Task<IActionResult> Create(BoxCreateDTO boxCreateDTO)
        {
            var box = this.mapper.Map<Box>(boxCreateDTO);
            var createdBox = await this.repository.CreateBoxAsync(box);

            return CreatedAtAction(nameof(this.GetById), new { id = createdBox.Id }, createdBox);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(BoxCreateDTO), 200)]
        public async Task<IActionResult> Update(int id, BoxCreateDTO boxCreateDTO)
        {
            var box = this.mapper.Map<Box>(boxCreateDTO);
            box.Id = id;

            var success = await this.repository.UpdateBoxAsync(box);

            if (!success)
            {
                return NotFound("Box with this ID not found.");
            }

            return NoContent();
        }
        
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await this.repository.DeleteBoxAsync(id);

            if (!success)
            {
                return NotFound("Box with this ID not found.");
            }

            return NoContent(); 
        }

    }
}
