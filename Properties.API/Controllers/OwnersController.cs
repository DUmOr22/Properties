using Microsoft.AspNetCore.Mvc;
using Properties.Application.Interfaces;
using Properties.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Properties.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OwnersController : ControllerBase
    {
        private readonly IOwnerService _ownerService;
        private readonly ILogger<OwnersController> _logger;

        public OwnersController(IOwnerService ownerService, ILogger<OwnersController> logger)
        {
            _ownerService = ownerService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResponseDto<OwnerDto>>> GetAllOwners([FromQuery] OwnerFilterDto filter)
        {
            try
            {
                _logger.LogInformation("Getting owners with filters: {@Filter}", filter);
                
                if (filter == null)
                {
                    filter = new OwnerFilterDto();
                }

                var paginatedOwners = await _ownerService.GetAllOwnersAsync(filter);
                _logger.LogInformation("Successfully retrieved {Count} owners out of {Total}", 
                    paginatedOwners.Data.Count, paginatedOwners.TotalCount);
                
                return Ok(paginatedOwners);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting owners with filters");
                return StatusCode(500, "An error occurred while retrieving owners");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OwnerDto>> GetOwnerById(string id)
        {
            try
            {
                _logger.LogInformation("Getting owner with ID: {OwnerId}", id);
                
                if (string.IsNullOrWhiteSpace(id))
                {
                    _logger.LogWarning("Invalid owner ID provided: {OwnerId}", id);
                    return BadRequest("Owner ID cannot be null or empty");
                }

                var owner = await _ownerService.GetOwnerByIdAsync(id);
                if (owner == null)
                {
                    _logger.LogWarning("Owner not found with ID: {OwnerId}", id);
                    return NotFound($"Owner with ID {id} not found");
                }

                _logger.LogInformation("Successfully retrieved owner with ID: {OwnerId}", id);
                return Ok(owner);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting owner with ID: {OwnerId}", id);
                return StatusCode(500, "An error occurred while retrieving the owner");
            }
        }

        [HttpPost]
        public async Task<ActionResult<OwnerDto>> CreateOwner(OwnerDto ownerDto)
        {
            try
            {
                _logger.LogInformation("Creating new owner with name: {OwnerName}", ownerDto?.Name);

                if (ownerDto == null)
                {
                    _logger.LogWarning("Attempted to create owner with null data");
                    return BadRequest("Owner data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for owner creation");
                    return BadRequest(ModelState);
                }

                var createdOwner = await _ownerService.AddOwnerAsync(ownerDto);
                _logger.LogInformation("Successfully created owner with ID: {OwnerId}", createdOwner.Id);
                
                return CreatedAtAction(nameof(GetOwnerById), new { id = createdOwner.Id }, createdOwner);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating owner");
                return StatusCode(500, "An error occurred while creating the owner");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateOwner(string id, OwnerDto ownerDto)
        {
            try
            {
                _logger.LogInformation("Updating owner with ID: {OwnerId}", id);

                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest("Owner ID cannot be null or empty");
                }

                if (ownerDto == null)
                {
                    return BadRequest("Owner data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }
                ownerDto.Id = id;

                await _ownerService.UpdateOwnerAsync(ownerDto);
                _logger.LogInformation("Successfully updated owner with ID: {OwnerId}", id);
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating owner with ID: {OwnerId}", id);
                return StatusCode(500, "An error occurred while updating the owner");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteOwner(string id)
        {
            try
            {
                _logger.LogInformation("Deleting owner with ID: {OwnerId}", id);

                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest("Owner ID cannot be null or empty");
                }

                await _ownerService.DeleteOwnerAsync(id);
                _logger.LogInformation("Successfully deleted owner with ID: {OwnerId}", id);
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting owner with ID: {OwnerId}", id);
                return StatusCode(500, "An error occurred while deleting the owner");
            }
        }
    }
}