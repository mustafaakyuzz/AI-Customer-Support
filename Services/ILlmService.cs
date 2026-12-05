using AiCustomerSupport.Api.Models;

namespace AiCustomerSupport.Api.Services
{
    public interface ILlmService
    {
        Task<CustomerMessageResponse> AnalyzeMessageAsync(string message);
    }
}
