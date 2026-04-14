using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ClaimsIngestionService.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ClaimsController : ControllerBase
    {
        [HttpPost("ingest")]
        public async Task<IActionResult> IngestClaim([FromBody] object claimPayload)
        {
            // Validate claim payload
            // Publish to Kafka topic 'medicaid-claims-raw'
            // Return 202 Accepted for async processing
            await Task.CompletedTask;
            return Accepted(new { Message = "Claim accepted and queued for processing." });
        }
    }
}
