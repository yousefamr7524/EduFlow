using EduFlow.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, string>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public DeleteUserHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<string> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id);

        if (user == null)
            return "User not found";

        // 🔥 Soft Delete
        user.IsDeleted = true;
        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return string.Join(", ", result.Errors.Select(e => e.Description));

        return "User deactivated successfully";
    }
}