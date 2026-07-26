namespace GlamApp.Services.Interfaces;

public interface IAccountService
{
    Task AsignarRolAsync(string userId, string rol);
    Task RemoverRolAsync(string userId, string rol);
    Task<IList<string>> ObtenerRolesAsync(string userId);
    Task<bool> TieneRolAsync(string userId, string rol);
}
