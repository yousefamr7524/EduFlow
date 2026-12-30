using EduFlow.Infrastructure.Features.Auth.Queries;
using MediatR;

public record GetAllUsersQuery() : IRequest<List<UserDto>>;