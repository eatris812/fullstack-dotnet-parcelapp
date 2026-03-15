using BackendApi.DTOs;
using BackendApi.Data;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BackendApi.Models;

namespace BackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LockersController : ControllerBase
    {
        private readonly LockerRepository repository;
        private readonly IMapper mapper;

        public LockersController(LockerRepository repository, IMapper mapper)
        {
            this.repository = repository; 
            this.mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        [ProducesResponseType(typeof(LockerDTO), 200)]
        public async Task<IActionResult> GetAll()
        {
            var lockers = await this.repository.GetAllAsync();
            return Ok(lockers);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        [ProducesResponseType(typeof(LockerDTO), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var locker = await this.repository.GetByIdAsync(id);

            if (locker == null)
            {
                return NotFound("Locker with this ID doesnt exist.");
            }

            return Ok(locker);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(LockerCreateDTO), 200)]
        public async Task<IActionResult> Create(LockerCreateDTO createDto)
        {
            var result = await this.repository.CreateAsync(createDto);

            if (result == null)
            {
                return BadRequest("Box with this ID doesnt exist.");
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, LockerCreateDTO lockerCreateDTO)
        {
            var locker = this.mapper.Map<Locker>(lockerCreateDTO);
            locker.Id = id;

            var result = await this.repository.UpdateAsync(locker);

            if (result == 0)
            {
                return NoContent();
            }
            else if (result == 1)
            {
                return NotFound("Locker with this ID not found.");
            } 
            else if (result == 2)
            {
                return BadRequest("State can only be changed if the locker is empty or broken.");
            }
            else if (result == 3)
            {
                return BadRequest("Box with this ID not found.");
            }
            return BadRequest();
        }


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await this.repository.DeleteAsync(id);

            if (result == 0)
            {
                return NotFound("Locker with this ID not found.");
            }
            if (result == -1 || result == -2)
            {
                return BadRequest("The locker is in use, removal is not possible.");
            }

            return NoContent();
        }

        [HttpGet("state-history/{id}")]
        [Authorize(Roles = "User,Admin")]
        [ProducesResponseType(typeof(LockerStateHistory), 200)]
        public async Task<IActionResult> GetStateHistory(int id)
        {
            var locker = await this.repository.GetByIdAsync(id);

            if (locker == null)
            {
                return NotFound("Locker with this ID doesn't exist.");
            }

            var history = await this.repository.GetStateHistoryAsync(id);

            return Ok(history);
        }



    }
}
