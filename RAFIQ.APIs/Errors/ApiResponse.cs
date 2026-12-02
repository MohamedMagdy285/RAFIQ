namespace RAFIQ.APIs.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }

        public ApiResponse(int statusCode, string? message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetDefaultMessageForStatusCode(statusCode);
        }

        private string? GetDefaultMessageForStatusCode(int statusCode)
        {
            return statusCode switch
            {
                400 => "I tried to understand your request… I really did.",
                401 => "You need to log in first. No sneaking in.",
                404 => "This endpoint went out to buy milk and never came back.",
                500 => "The server is going through something.",
                _ => null,
            };
        }
    }
}
