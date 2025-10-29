using Microsoft.AspNetCore.Http;
using PrivateEntityApp.DTO;
using PrivateEntityApp.Models;
using PrivateEntityApp.Repositories.Interfaces;
using PrivateEntityApp.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace PrivateEntityApp.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class PrivateEntityController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly ILogger<PrivateEntityController> _logger;
        
        public PrivateEntityController(
            IUnitOfWork unitOfWork,
            IImageService imageService,
            ILogger<PrivateEntityController> logger)
        {
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _logger = logger;
        }
        
        // GET: api/privateEntities/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ReadPrivateEntityDto>> GetById(int id)
        {
            var privateEntity = await _unitOfWork.PrivateEntities.GetByIdAsync(id);
            
            if (privateEntity == null)
                return NotFound(new { message = "private entity not found" });
            
            var dto = MapToDto(privateEntity);
            return Ok(dto);
        }
        
        // GET: api/privateEntities/search
        [HttpGet("search")]
        public async Task<ActionResult<PagedResult<ReadPrivateEntityDto>>> Search([FromQuery] SearchPrivateEntityDto searchDto)
        {
            var result = await _unitOfWork.PrivateEntities.SearchAsync(searchDto);
            
            var dtoResult = new PagedResult<ReadPrivateEntityDto>
            {
                Items = result.Items.Select(MapToDto).ToList(),
                TotalCount = result.TotalCount,
                Page = result.Page,
                PageSize = result.PageSize
            };
            
            return Ok(dtoResult);
        }
        
        // POST: api/privateEntities
        [HttpPost]
        public async Task<ActionResult<ReadPrivateEntityDto>> Create([FromBody] CreatePrivateEntityDto dto)
        {
            // Check if city exists
            var city = await _unitOfWork.Cities.GetByIdAsync(dto.CityId);
            if (city == null)
                return BadRequest(new { message = "Invalid city" });
            
            var privateEntity = new PrivateEntity
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                PersonalNumber = dto.PersonalNumber,
                DateOfBirth = dto.DateOfBirth,
                CityId = dto.CityId,
                PhoneNumbers = dto.PhoneNumbers.Select(p => new PhoneNumber
                {
                    Type = p.Type,
                    Number = p.Number
                }).ToList()
            };
            
            await _unitOfWork.PrivateEntities.AddAsync(privateEntity);
            await _unitOfWork.SaveChangesAsync();
            
            var createdIndividual = await _unitOfWork.PrivateEntities.GetByIdAsync(privateEntity.Id);
            return CreatedAtAction(nameof(GetById), new { id = privateEntity.Id }, MapToDto(createdIndividual!));
        }
        
        // PUT: api/privateEntities/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdatePrivateEntityDto dto)
        {
            var privateEntity = await _unitOfWork.PrivateEntities.GetByIdAsync(id);
            
            if (privateEntity == null)
                return NotFound(new { message = "Private Entity not found" });
            
            // Check if city exists
            var city = await _unitOfWork.Cities.GetByIdAsync(dto.CityId);
            if (city == null)
                return BadRequest(new { message = "Invalid city" });
            
            // Update basic information
            privateEntity.FirstName = dto.FirstName;
            privateEntity.LastName = dto.LastName;
            privateEntity.Gender = dto.Gender;
            privateEntity.PersonalNumber = dto.PersonalNumber;
            privateEntity.DateOfBirth = dto.DateOfBirth;
            privateEntity.CityId = dto.CityId;
            
            // Update phone numbers (remove old, add new)
            privateEntity.PhoneNumbers.Clear();
            foreach (var phoneDto in dto.PhoneNumbers)
            {
                privateEntity.PhoneNumbers.Add(new PhoneNumber
                {
                    Type = phoneDto.Type,
                    Number = phoneDto.Number,
                    PrivateEntityId = id
                });
            }
            
            await _unitOfWork.PrivateEntities.UpdateAsync(privateEntity);
            await _unitOfWork.SaveChangesAsync();
            
            return NoContent();
        }
        
        // POST: api/privateEntities/{id}/image
        [HttpPost("{id}/image")]
        public async Task<ActionResult> UploadImage(int id, IFormFile image)
        {
            var individual = await _unitOfWork.PrivateEntities.GetByIdAsync(id);
            
            if (individual == null)
                return NotFound(new { message = "Private entity not found" });
            
            try
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(individual.ImagePath))
                {
                    await _imageService.DeleteImageAsync(individual.ImagePath);
                }
                
                // Save new image
                var imagePath = await _imageService.SaveImageAsync(image, id);
                individual.ImagePath = imagePath;
                
                await _unitOfWork.PrivateEntities.UpdateAsync(individual);
                await _unitOfWork.SaveChangesAsync();
                
                return Ok(new { imagePath });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        
        // POST: api/individuals/{id}/related
        [HttpPost("{id}/related")]
        public async Task<ActionResult> AddRelatedIndividual(int id, [FromBody] RelatedEntityDto dto)
        {
            var individual = await _unitOfWork.PrivateEntities.GetByIdAsync(id);
            
            if (individual == null)
                return NotFound(new { message = "Individual not found" });
            
            // Check if related individual exists
            var relatedExists = await _unitOfWork.PrivateEntities.ExistsAsync(dto.RelatedEntityId);
            if (!relatedExists)
                return BadRequest(new { message = "Related individual not found" });
            
            // Check if relationship already exists
            if (individual.RelatedEntities.Any(r => r.RelatedEntityId == dto.RelatedEntityId))
                return BadRequest(new { message = "Relationship already exists" });
            
            individual.RelatedEntities.Add(new RelatedEntity
            {
                PrivateEntityId = id,
                RelatedEntityId = dto.RelatedEntityId,
                RelationType = dto.RelationType
            });
            
            await _unitOfWork.SaveChangesAsync();
            
            return Ok(new { message = "Related individual added successfully" });
        }
        
        // DELETE: api/individuals/{id}/related/{relatedId}
        [HttpDelete("{id}/related/{relatedId}")]
        public async Task<ActionResult> RemoveRelatedIndividual(int id, int relatedId)
        {
            var individual = await _unitOfWork.PrivateEntities.GetByIdAsync(id);
            
            if (individual == null)
                return NotFound(new { message = "Individual not found" });
            
            var relationship = individual.RelatedEntities
                .FirstOrDefault(r => r.RelatedEntityId == relatedId);
            
            if (relationship == null)
                return NotFound(new { message = "Relationship not found" });
            
            individual.RelatedEntities.Remove(relationship);
            await _unitOfWork.SaveChangesAsync();
            
            return Ok(new { message = "Related individual removed successfully" });
        }
        
        // DELETE: api/individuals/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var individual = await _unitOfWork.PrivateEntities.GetByIdAsync(id);
            
            if (individual == null)
                return NotFound(new { message = "Individual not found" });
            
            // Delete image if exists
            if (!string.IsNullOrEmpty(individual.ImagePath))
            {
                await _imageService.DeleteImageAsync(individual.ImagePath);
            }
            
            await _unitOfWork.PrivateEntities.DeleteAsync(individual);
            await _unitOfWork.SaveChangesAsync();
            
            return Ok(new { message = "Individual deleted successfully" });
        }
        
        private ReadPrivateEntityDto MapToDto(PrivateEntity individual)
        {
            return new ReadPrivateEntityDto
            {
                Id = individual.Id,
                FirstName = individual.FirstName,
                LastName = individual.LastName,
                Gender = individual.Gender,
                PersonalNumber = individual.PersonalNumber,
                DateOfBirth = individual.DateOfBirth,
                CityId = individual.CityId,
                CityName = individual.City.Name = string.Empty,
                ImagePath = individual.ImagePath,
                PhoneNumbers = individual.PhoneNumbers.Select(p => new PhoneNumberDto
                {
                    Type = p.Type,
                    Number = p.Number
                }).ToList(),
                RelatedEntities = individual.RelatedEntities.Select(r => new RelatedEntityDto
                {
                    RelationType = r.RelationType,
                    RelatedEntityId = r.RelatedEntityId
                }).ToList()
            };
        }
    }
