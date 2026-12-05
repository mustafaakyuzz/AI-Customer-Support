using AiCustomerSupport.Api.Models;
using AiCustomerSupport.Api.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiCustomerSupport.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerSupportController : ControllerBase
    {
        private readonly ILlmService _llmService;
        public CustomerSupportController(ILlmService llmService)
        {
            _llmService = llmService;
        }

        [HttpPost("analyze")]
        public async Task<IActionResult> AnalyzeMessage([FromBody] CustomerMessageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.message))
            {
                return BadRequest("Message cannot be empty.");
            }

            var result = await _llmService.AnalyzeMessageAsync(request.message);

            return Ok(result);
        }
    }
}
