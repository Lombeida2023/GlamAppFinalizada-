using GlamApp.Data;
using GlamApp.Models;
using GlamApp.Services.Interfaces;

namespace GlamApp.Services;

public class AuditService : IAuditService
{
    private readonly AppDbContext _context;

    public AuditService(AppDbContext context) => _context = context;

    public async Task RegistrarAsync(
        string accion,
        string entidad,
        string idEntidad,
        string? usuarioId = null,
        string? ip = null,
        string? valorAnterior = null,
        string? valorNuevo = null)
    {
        _context.AuditoriaLogs.Add(new AuditoriaLog
        {
            Accion = accion,
            Entidad = entidad,
            IdentificadorEntidad = idEntidad,
            UsuarioId = usuarioId,
            DireccionIP = ip,
            ValorAnterior = valorAnterior,
            ValorNuevo = valorNuevo,
            FechaCreacion = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }
}
