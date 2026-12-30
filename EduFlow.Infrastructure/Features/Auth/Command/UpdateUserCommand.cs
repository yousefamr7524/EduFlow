using MediatR;

public record UpdateUserCommand(
    string Id,
    string Name,
    string Email,
    string Phone,
    string Role
) : IRequest<string>;