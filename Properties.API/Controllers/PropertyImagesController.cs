using Microsoft.AspNetCore.Mvc;
using Properties.Application.Interfaces;
using Properties.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Properties.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyImagesController : ControllerBase
    {
        private readonly IPropertyImageService _propertyImageService;
        private readonly ILogger<PropertyImagesController> _logger;

        public PropertyImagesController(IPropertyImageService propertyImageService, ILogger<PropertyImagesController> logger)
        {
            _propertyImageService = propertyImageService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PropertyImageDto>>> GetAll([FromQuery] string idProperty)
        {
            try
            {
                _logger.LogInformation("Getting property images for property ID: {PropertyId}", idProperty);
                
                if (string.IsNullOrWhiteSpace(idProperty))
                {
                    _logger.LogWarning("Property ID is required for getting property images");
                    return BadRequest("Property ID cannot be null or empty");
                }

                var propertyImages = await _propertyImageService.GetAllAsync(idProperty);
                _logger.LogInformation("Successfully retrieved {Count} images for property ID: {PropertyId}", 
                    propertyImages?.Count() ?? 0, idProperty);
                
                return Ok(propertyImages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting property images for property ID: {PropertyId}", idProperty);
                return StatusCode(500, "An error occurred while retrieving property images");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyImageDto>> GetById(string id)
        {
            try
            {
                _logger.LogInformation("Getting property image with ID: {ImageId}", id);
                
                if (string.IsNullOrWhiteSpace(id))
                {
                    _logger.LogWarning("Invalid property image ID provided: {ImageId}", id);
                    return BadRequest("Property image ID cannot be null or empty");
                }

                var propertyImage = await _propertyImageService.GetByIdAsync(id);
                if (propertyImage == null)
                {
                    _logger.LogWarning("Property image not found with ID: {ImageId}", id);
                    return NotFound($"Property image with ID {id} not found");
                }

                _logger.LogInformation("Successfully retrieved property image with ID: {ImageId}", id);
                return Ok(propertyImage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting property image with ID: {ImageId}", id);
                return StatusCode(500, "An error occurred while retrieving the property image");
            }
        }

        [HttpPost]
        public async Task<ActionResult<PropertyImageDto>> Create(PropertyImageDto propertyImageDto)
        {
            try
            {
                _logger.LogInformation("Creating new property image for property ID: {PropertyId}", propertyImageDto?.IdProperty);

                if (propertyImageDto == null)
                {
                    _logger.LogWarning("Attempted to create property image with null data");
                    return BadRequest("Property image data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for property image creation");
                    return BadRequest(ModelState);
                }

                var createdPropertyImage = await _propertyImageService.AddAsync(propertyImageDto);
                _logger.LogInformation("Successfully created property image with ID: {ImageId} for property: {PropertyId}", 
                    createdPropertyImage.Id, createdPropertyImage.IdProperty);
                
                return CreatedAtAction(nameof(GetById), new { id = createdPropertyImage.Id }, createdPropertyImage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating property image for property ID: {PropertyId}", propertyImageDto?.IdProperty);
                return StatusCode(500, "An error occurred while creating the property image");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, PropertyImageDto propertyImageDto)
        {
            try
            {
                _logger.LogInformation("Updating property image with ID: {ImageId}", id);

                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest("Property image ID cannot be null or empty");
                }

                if (propertyImageDto == null)
                {
                    return BadRequest("Property image data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != propertyImageDto.Id)
                {
                    _logger.LogWarning("Property image ID mismatch. Route ID: {RouteId}, DTO ID: {DtoId}", id, propertyImageDto.Id);
                    return BadRequest("Property image ID in route does not match ID in request body");
                }

                // Verificar que la imagen existe antes de actualizar
                var existingImage = await _propertyImageService.GetByIdAsync(id);
                if (existingImage == null)
                {
                    _logger.LogWarning("Property image not found for update with ID: {ImageId}", id);
                    return NotFound($"Property image with ID {id} not found");
                }

                await _propertyImageService.UpdateAsync(propertyImageDto);
                _logger.LogInformation("Successfully updated property image with ID: {ImageId}", id);
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating property image with ID: {ImageId}", id);
                return StatusCode(500, "An error occurred while updating the property image");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                _logger.LogInformation("Deleting property image with ID: {ImageId}", id);

                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest("Property image ID cannot be null or empty");
                }

                // Verificar que la imagen existe antes de eliminar
                var existingImage = await _propertyImageService.GetByIdAsync(id);
                if (existingImage == null)
                {
                    _logger.LogWarning("Property image not found for deletion with ID: {ImageId}", id);
                    return NotFound($"Property image with ID {id} not found");
                }

                await _propertyImageService.DeleteAsync(id);
                _logger.LogInformation("Successfully deleted property image with ID: {ImageId}", id);
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting property image with ID: {ImageId}", id);
                return StatusCode(500, "An error occurred while deleting the property image");
            }
        }
    }
}