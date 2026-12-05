namespace AiCustomerSupport.Api.Models
{
    public class CustomerMessageResponse
    {
        public string Category { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
    }
}
