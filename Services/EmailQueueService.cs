using GlamApp.Data;
using GlamApp.Models;
using GlamApp.Services.Interfaces;

namespace GlamApp.Services;

public class EmailQueueService : IEmailService
{
    private readonly AppDbContext _context;

    public EmailQueueService(AppDbContext context) => _context = context;

    public async Task EnqueueAsync(string destinatario, string asunto, string cuerpo, string tipo)
    {
        _context.NotificacionesEmail.Add(new NotificacionEmail
        {
            Destinatario = destinatario,
            Asunto = asunto,
            Cuerpo = cuerpo,
            TipoNotificacion = tipo,
            Estado = "Pendiente",
            FechaSolicitud = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
    }
}
