using Microsoft.AspNetCore.Mvc;
using Properties.Application.Interfaces;
using Properties.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Properties.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyTracesController : ControllerBase
    {
        private readonly IPropertyTraceService _propertyTraceService;
        private readonly ILogger<PropertyTracesController> _logger;

        public PropertyTracesController(IPropertyTraceService propertyTraceService, ILogger<PropertyTracesController> logger)
        {
            _propertyTraceService = propertyTraceService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PropertyTraceDto>>> GetAll([FromQuery] string idProperty)
        {
            try
            {
                _logger.LogInformation("Getting property traces for property ID: {PropertyId}", idProperty);
                
                if (string.IsNullOrWhiteSpace(idProperty))
                {
                    _logger.LogWarning("Property ID is required for getting property traces");
                    return BadRequest("Property ID cannot be null or empty");
                }

                var propertyTraces = await _propertyTraceService.GetAllAsync(idProperty);
                _logger.LogInformation("Successfully retrieved {Count} traces for property ID: {PropertyId}", 
                    propertyTraces?.Count() ?? 0, idProperty);
                
                return Ok(propertyTraces);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting property traces for property ID: {PropertyId}", idProperty);
                return StatusCode(500, "An error occurred while retrieving property traces");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PropertyTraceDto>> GetById(string id)
        {
            try
            {
                _logger.LogInformation("Getting property trace with ID: {TraceId}", id);
                
                if (string.IsNullOrWhiteSpace(id))
                {
                    _logger.LogWarning("Invalid property trace ID provided: {TraceId}", id);
                    return BadRequest("Property trace ID cannot be null or empty");
                }

                var propertyTrace = await _propertyTraceService.GetByIdAsync(id);
                if (propertyTrace == null)
                {
                    _logger.LogWarning("Property trace not found with ID: {TraceId}", id);
                    return NotFound($"Property trace with ID {id} not found");
                }

                _logger.LogInformation("Successfully retrieved property trace with ID: {TraceId}", id);
                return Ok(propertyTrace);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while getting property trace with ID: {TraceId}", id);
                return StatusCode(500, "An error occurred while retrieving the property trace");
            }
        }

        [HttpPost]
        public async Task<ActionResult<PropertyTraceDto>> Create(PropertyTraceDto propertyTraceDto)
        {
            try
            {
                _logger.LogInformation("Creating new property trace for property ID: {PropertyId}", propertyTraceDto?.IdProperty);

                if (propertyTraceDto == null)
                {
                    _logger.LogWarning("Attempted to create property trace with null data");
                    return BadRequest("Property trace data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for property trace creation");
                    return BadRequest(ModelState);
                }

                var createdPropertyTrace = await _propertyTraceService.AddAsync(propertyTraceDto);
                _logger.LogInformation("Successfully created property trace with ID: {TraceId} for property: {PropertyId}", 
                    createdPropertyTrace.Id, createdPropertyTrace.IdProperty);
                
                return CreatedAtAction(nameof(GetById), new { id = createdPropertyTrace.Id }, createdPropertyTrace);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating property trace for property ID: {PropertyId}", propertyTraceDto?.IdProperty);
                return StatusCode(500, "An error occurred while creating the property trace");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, PropertyTraceDto propertyTraceDto)
        {
            try
            {
                _logger.LogInformation("Updating property trace with ID: {TraceId}", id);

                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest("Property trace ID cannot be null or empty");
                }

                if (propertyTraceDto == null)
                {
                    return BadRequest("Property trace data cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != propertyTraceDto.Id)
                {
                    _logger.LogWarning("Property trace ID mismatch. Route ID: {RouteId}, DTO ID: {DtoId}", id, propertyTraceDto.Id);
                    return BadRequest("Property trace ID in route does not match ID in request body");
                }

                // Verificar que el trace existe antes de actualizar
                var existingTrace = await _propertyTraceService.GetByIdAsync(id);
                if (existingTrace == null)
                {
                    _logger.LogWarning("Property trace not found for update with ID: {TraceId}", id);
                    return NotFound($"Property trace with ID {id} not found");
                }

                var updatedPropertyTrace = await _propertyTraceService.UpdateAsync(propertyTraceDto);
                if (updatedPropertyTrace == null)
                {
                    _logger.LogWarning("Property trace update failed for ID: {TraceId}", id);
                    return NotFound($"Property trace with ID {id} not found");
                }

                _logger.LogInformation("Successfully updated property trace with ID: {TraceId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating property trace with ID: {TraceId}", id);
                return StatusCode(500, "An error occurred while updating the property trace");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            try
            {
                _logger.LogInformation("Deleting property trace with ID: {TraceId}", id);

                if (string.IsNullOrWhiteSpace(id))
                {
                    return BadRequest("Property trace ID cannot be null or empty");
                }

                // Verificar que el trace existe antes de eliminar
                var existingTrace = await _propertyTraceService.GetByIdAsync(id);
                if (existingTrace == null)
                {
                    _logger.LogWarning("Property trace not found for deletion with ID: {TraceId}", id);
                    return NotFound($"Property trace with ID {id} not found");
                }

                await _propertyTraceService.DeleteAsync(id);
                _logger.LogInformation("Successfully deleted property trace with ID: {TraceId}", id);
                
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting property trace with ID: {TraceId}", id);
                return StatusCode(500, "An error occurred while deleting the property trace");
            }
        }
    }
}