using GlamApp.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GlamApp.Services;

public class AccountService : IAccountService
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AccountService(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task AsignarRolAsync(string userId, string rol)
    {
        if (!await _roleManager.RoleExistsAsync(rol))
            await _roleManager.CreateAsync(new IdentityRole(rol));

        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("Usuario no encontrado.");

        if (!await _userManager.IsInRoleAsync(user, rol))
            await _userManager.AddToRoleAsync(user, rol);
    }

    public async Task RemoverRolAsync(string userId, string rol)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("Usuario no encontrado.");

        if (await _userManager.IsInRoleAsync(user, rol))
            await _userManager.RemoveFromRoleAsync(user, rol);
    }

    public async Task<IList<string>> ObtenerRolesAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("Usuario no encontrado.");

        return await _userManager.GetRolesAsync(user);
    }

    public async Task<bool> TieneRolAsync(string userId, string rol)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        return await _userManager.IsInRoleAsync(user, rol);
    }
}
