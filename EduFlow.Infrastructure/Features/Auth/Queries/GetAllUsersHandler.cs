using EduFlow.Domain.Entities;
using EduFlow.Infrastructure.Features.Auth.Queries;
using MediatR;
using Microsoft.AspNetCore.Identity;

public class GetAllUsersHandler : IRequestHandler<GetAllUsersQuery, List<UserDto>>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public GetAllUsersHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public Task<List<UserDto>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = _userManager.Users
            .Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                IsAccessCodeVerified = u.IsAccessCodeVerified
            })
            .ToList();

        return Task.FromResult(users);
    }
}