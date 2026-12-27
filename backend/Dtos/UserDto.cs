namespace BusinessManagementApi.Dtos;

public record RegisterUserDto(
    string Username,
    string Email,
    string Password);

public record LoginUserDto(
    string Email,
    string Password);

public record UserDto(
    Guid Id,
    string Username,
    string Email,
    DateTime? LastSignInAt,
    DateTime CreatedAt);