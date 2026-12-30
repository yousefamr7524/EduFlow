using MediatR;

public record DeleteUserCommand(string Id) : IRequest<string>;