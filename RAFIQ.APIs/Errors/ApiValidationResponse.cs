namespace RAFIQ.APIs.Errors
{
    public class ApiValidationResponse : ApiResponse
    {
        public IEnumerable<string> Errors { get; set; } = new List<string>();

        public ApiValidationResponse() : base(400)
        {
        }
    }
}
