using Microsoft.AspNetCore.Mvc;
using Properties.Application.Interfaces;
using Properties.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Properties.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertiesController : ControllerBase
    {
        private readonly IPropertyService _propertyService;
        private readonly ILogger<PropertiesController> _logger;

        public PropertiesController(IPropertyService propertyService, ILogger<PropertiesController> logger)
        {
            _propertyService = propertyService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<PaginatedResponseDto<PropertyDto>>> GetAllProperties([FromQuery] PropertyFilterDto filter)
        {
            try
            {
                _logger.LogInformation("Getting properties with filters: {@Filter}", filter);
                
                if (filter == null)
                {
                    filter = new PropertyFilterDto();
                }

                var paginatedProperties = await _propertyService.GetAllPropertiesAsync(filter);
                _logger.LogInformation("Successfully retrieved {Count} properties out of {Total}", 
                    paginatedProperties.Data.Count, paginatedProperties.TotalCount);
                
                return Ok(paginatedProperties);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting properties with filters");
                return StatusCode(500, "An error occurred while retrieving properties");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyDto>> GetPropertyById(string id)
        {
            try
            {
                _logger.LogInformation("Getting property with ID: {PropertyId}", id);
                
                if (string.IsNullOrWhiteSpace(id))
                {
                    _logger.LogWarning("Invalid property ID provided: {PropertyId}", id);
                    return BadRequest("Property ID cannot be null or empty");
                }

                var property = await _propertyService.GetPropertyByIdAsync(id);
                if (property == null)
                {
                    _logger.LogWarning("Property not found with ID: {PropertyId}", id);
                    return NotFound($"Property with ID {id} not found");
                }

                _logger.LogInformation("Successfully retrieved property with ID: {PropertyId}", id);
                return Ok(property);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting property with ID: {PropertyId}", id);
                return StatusCode(500, "An error occurred while retrieving the property");
            }
        }

        [HttpPost]
        public async Task<ActionResult<PropertyDto>> CreateProperty(PropertyDto propertyDto)
        {
            try
            {
                _logger.LogInformation("Creating new property with name: {PropertyName}", propertyDto?.Name);

                if (propertyDto == null)
                {
                    _logger.LogWarning("Attempted to create property with null data");
                    return BadRequest("Property data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for property creation");
                    return BadRequest(ModelState);
                }

                var createdProperty = await _propertyService.AddPropertyAsync(propertyDto);
                _logger.LogInformation("Successfully created property with ID: {PropertyId}", createdProperty.Id);
                
                return CreatedAtAction(nameof(GetPropertyById), new { id = createdProperty.Id }, createdProperty);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating property");
                return StatusCode(500, "An error occurred while creating the property");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateProperty(string id, PropertyDto propertyDto)
        {
            try
            {
                _logger.LogInformation("Updating property with ID: {PropertyId}", id);

                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest("Property ID cannot be null or empty");
                }

                if (propertyDto == null)
                {
                    return BadRequest("Property data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                propertyDto.Id = id;

                var updatedProperty = await _propertyService.UpdatePropertyAsync(propertyDto);
                if (updatedProperty == null)
                {
                    _logger.LogWarning("Property not found for update with ID: {PropertyId}", id);
                    return NotFound($"Property with ID {id} not found");
                }

                _logger.LogInformation("Successfully updated property with ID: {PropertyId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating property with ID: {PropertyId}", id);
                return StatusCode(500, "An error occurred while updating the property");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProperty(string id)
        {
            try
            {
                _logger.LogInformation("Deleting property with ID: {PropertyId}", id);

                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest("Property ID cannot be null or empty");
                }

                await _propertyService.DeletePropertyAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting property with ID: {PropertyId}", id);
                return StatusCode(500, "An error occurred while deleting the property");
            }
        }
    }
}