using CampusTicketSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTicketSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Department,Support")]
    public class AgentController : ControllerBase
    {
        private readonly IAgentService _agentService;
        private readonly ILogger<AgentController> _logger;

        public AgentController(
            IAgentService agentService,
            ILogger<AgentController> logger)
        {
            _agentService = agentService;
            _logger = logger;
        }

        [HttpPost("workflow/{ticketId}")]
        public async Task<IActionResult> ProcessWorkflow(int ticketId, [FromQuery] bool autoExecute = false)
        {
            try
            {
                _logger.LogInformation("Agent Controller: Processing workflow for ticket {TicketId}, AutoExecute: {AutoExecute}", ticketId, autoExecute);
                
                var result = await _agentService.ProcessTicketWorkflowAsync(ticketId, autoExecute);
                
                if (result.Success)
                {
                    return Ok(result);
                }
                
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Agent Controller: Error processing workflow for ticket {TicketId}", ticketId);
                return StatusCode(500, new { error = "Workflow işlemi sırasında hata oluştu." });
            }
        }

        [HttpGet("analyze/{ticketId}")]
        public async Task<IActionResult> AnalyzeTicket(int ticketId)
        {
            try
            {
                _logger.LogInformation("Agent Controller: Analyzing ticket {TicketId}", ticketId);
                
                var result = await _agentService.AnalyzeTicketAsync(ticketId);
                
                if (result.Success)
                {
                    return Ok(result);
                }
                
                return BadRequest(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Agent Controller: Error analyzing ticket {TicketId}", ticketId);
                return StatusCode(500, new { error = "Ticket analizi sırasında hata oluştu." });
            }
        }
    }
}

