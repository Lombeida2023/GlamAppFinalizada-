namespace GlamApp.Services.Interfaces;

public interface IAuditService
{
    Task RegistrarAsync(
        string accion,
        string entidad,
        string idEntidad,
        string? usuarioId = null,
        string? ip = null,
        string? valorAnterior = null,
        string? valorNuevo = null);
}
