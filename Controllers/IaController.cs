using GlamApp.Models.Ia;
using GlamApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlamApp.Controllers;

[Authorize]
[Route("api/ia")]
[ApiController]
public class IaController : ControllerBase
{
    private readonly OllamaService _ollama;

    public IaController(OllamaService ollama)
    {
        _ollama = ollama;
    }

    [HttpPost("generar")]
    public async Task<IActionResult> Generar([FromBody] OllamaRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Consulta))
            return BadRequest("La consulta no puede estar vacía.");

        var promptCompleto = $"Eres un asistente virtual de un salón de belleza llamado GlamApp. " +
            $"IMPORTANTE: Responde ÚNICAMENTE en español. No uses ningún otro idioma ni caracteres de otros alfabetos. " +
            $"Sé breve, amable y útil. " +
            $"Pregunta del usuario: {request.Consulta}";

        var respuesta = await _ollama.GenerarRespuestaAsync(promptCompleto);

        return Ok(new OllamaResponse { Respuesta = respuesta });
    }
}
