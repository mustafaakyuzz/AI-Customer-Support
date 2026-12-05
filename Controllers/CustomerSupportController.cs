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

        [HttpPost("reply/stream")]
        public async Task StreamReply([FromBody] CustomerMessageRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.message))
            {
                Response.StatusCode = StatusCodes.Status400BadRequest;
                await Response.WriteAsync("Message cannot be empty.", cancellationToken);
                return;
            }

            Response.ContentType = "text/plain; charset=utf-8";
            Response.Headers["Cache-Control"] = "no-cache";

            await foreach(var chunk in _llmService.StreamReplyAsync(request.message, cancellationToken))
            {
                await Response.WriteAsync(chunk, cancellationToken);
                await Response.Body.FlushAsync(cancellationToken);
            }
        }
    }
}
