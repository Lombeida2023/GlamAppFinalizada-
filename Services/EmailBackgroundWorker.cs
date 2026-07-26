using GlamApp.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;

namespace GlamApp.Services;

public class EmailBackgroundWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<EmailBackgroundWorker> _logger;

    public EmailBackgroundWorker(IServiceScopeFactory scopeFactory, ILogger<EmailBackgroundWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await ProcesarColaAsync(stoppingToken);
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task ProcesarColaAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var pendientes = await context.NotificacionesEmail
            .Where(n => n.Estado == "Pendiente" && n.Intentos < 3)
            .OrderBy(n => n.FechaSolicitud)
            .Take(10)
            .ToListAsync(ct);

        foreach (var notif in pendientes)
        {
            try
            {
                await sender.SendEmailAsync(notif.Destinatario, notif.Asunto, notif.Cuerpo);
                notif.Estado = "Enviado";
                notif.FechaEnvio = DateTime.UtcNow;
            }
            catch (Exception ex)
            {
                notif.Intentos++;
                notif.MensajeError = ex.Message[..Math.Min(ex.Message.Length, 500)];
                notif.Estado = notif.Intentos >= 3 ? "Fallido" : "Pendiente";
                _logger.LogWarning(ex, "Error al enviar correo a {Destinatario}", notif.Destinatario);
            }
        }

        if (pendientes.Count > 0)
            await context.SaveChangesAsync(ct);
    }
}
