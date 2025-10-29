using PrivateEntityApp.DTO;
using PrivateEntityApp.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace PrivateEntityApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        
        public ReportsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        
        // GET: api/reports/relationships
        [HttpGet("relationships")]
        public async Task<ActionResult<List<RelationReportDto>>> GetRelationshipReport()
        {
            var report = await _unitOfWork.PrivateEntities.GetRelationshipReportAsync();
            return Ok(report);
        }
    }
}