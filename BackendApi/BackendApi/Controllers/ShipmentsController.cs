using BackendApi.Data;
using BackendApi.Models;
using BackendApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;

namespace BackendApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ShipmentsController : ControllerBase
    {
        private readonly ShipmentRepository repository;
        private readonly IMapper mapper;

        public ShipmentsController(ShipmentRepository repository, IMapper mapper)
        {
            this.repository = repository;
            this.mapper = mapper;
        }

        [HttpGet]
        [Authorize(Roles = "User,Admin")]
        [ProducesResponseType(typeof(ShipmentDTO), 200)]
        public async Task<IActionResult> GetAll()
        {
            var list = await this.repository.GetAllAsync();
            var shipmentDTOs = this.mapper.Map<IEnumerable<ShipmentDTO>>(list);
            return Ok(shipmentDTOs);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "User,Admin")]
        [ProducesResponseType(typeof(ShipmentDTO), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await this.repository.GetByIdAsync(id);

            if (item == null)
            {
                return NotFound("Shipment with this ID doesnt exist.");
            }
                

            var shipmentDTO = this.mapper.Map<ShipmentDTO>(item);
            return Ok(shipmentDTO);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ShipmentCreateDTO), 200)]
        public async Task<IActionResult> Create(ShipmentCreateDTO createShipmentDTO)
        {
            var shipment = this.mapper.Map<Shipment>(createShipmentDTO);
            var result = await this.repository.CreateAsync(shipment);

            if (result == -1)
            {
                return NotFound("Locker not found.");
            }
            else if (result == -2)
            {
                return BadRequest("Locker must be empty to insert a new shipment.");
            }

            var shipmentDTO = this.mapper.Map<ShipmentDTO>(shipment);
            return CreatedAtAction(nameof(GetById), new { id = result }, shipmentDTO);
        }


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, ShipmentCreateDTO shipmentCreateDTO)
        {
            var shipment = await this.repository.GetByIdAsync(id);

            if (shipment == null)
            {
                return NotFound("Shipment with this ID doesnt exist.");
            }

            if (shipment.PickedUpAt != null)
            {
                return BadRequest("Shipment has already been issued and cannot be changed.");
            }

            this.mapper.Map(shipmentCreateDTO, shipment);
            await this.repository.UpdateAsync(shipment);

            return NoContent();
        }

        [HttpPost("pickup/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PickUp(int id)
        {
            var result = await this.repository.MarkAsPickedUpAsync(id);

            if (result == -1)
            {
                return BadRequest("Shipment with this ID doesn't exist.");
            }
            else if (result == -2)
            {
                return BadRequest("Shipment has already been picked up.");
            }

            return NoContent();

            
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await this.repository.DeleteAsync(id);

            if (result == -1)
            {
                return BadRequest("Shipment with this ID doesn't exist.");
            }
            else if (result == -2)
            {
                return BadRequest("Shipment has already been picked up.");
            }

            return NoContent();
            
        }


        [HttpGet("stats/last-month")]
        [Authorize(Roles = "User, Admin")]
        [ProducesResponseType(typeof(LockerShipmentStatsDTO), 200)]
        public async Task<IActionResult> GetShipmentStatsLastMonth()
        {
            var stats = await this.repository.GetShipmentStatsLastMonthAsync();
            return Ok(stats);
        }
    }
}
