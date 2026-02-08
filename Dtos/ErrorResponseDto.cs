namespace CapstoneProject.Dtos
{
    public class ErrorResponseDto
    {
        public string ErrorCode { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string TraceId { get; set; } = string.Empty;
        public int statusCode { get; set; }
        public List<string>? Errors { get; set; }
    }
}
