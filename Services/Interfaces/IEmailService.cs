namespace GlamApp.Services.Interfaces;

public interface IEmailService
{
    Task EnqueueAsync(string destinatario, string asunto, string cuerpo, string tipo);
}
