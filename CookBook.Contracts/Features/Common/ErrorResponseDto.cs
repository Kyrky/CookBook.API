namespace CookBook.Contracts.Features.Common;

public class ErrorResponseDto
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<ValidationErrorDto>? Errors { get; set; }
}

public class ValidationErrorDto
{
    public string Property { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}