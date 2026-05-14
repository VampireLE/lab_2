namespace Lab.Part3.Api.Contracts;

public sealed class UserCreateOrUpdateDto
{
    public string Login { get; set; } = string.Empty;
    public string PassHash { get; set; } = string.Empty;
}

public sealed class UserResponseDto
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string PassHash { get; set; } = string.Empty;
}

public sealed class MessageDto
{
    public string Message { get; set; } = string.Empty;
}
