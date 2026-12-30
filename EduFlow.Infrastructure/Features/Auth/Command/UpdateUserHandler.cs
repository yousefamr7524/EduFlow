using EduFlow.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, string>
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UpdateUserHandler(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<string> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.Id);

        if (user == null)
            return "User not found";

        // ✅ تحديث البيانات
        user.Name = request.Name;
        user.Email = request.Email;
        user.UserName = request.Email; // مهم مع Identity
        user.PhoneNumber = request.Phone;

        // ✅ تحديث الرول
        if (!string.IsNullOrEmpty(request.Role))
        {
            var currentRoles = await _userManager.GetRolesAsync(user);

            if (!currentRoles.Contains(request.Role))
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
                await _userManager.AddToRoleAsync(user, request.Role);
            }
        }

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            return string.Join(", ", result.Errors.Select(e => e.Description));

        return "User updated successfully";
    }
}