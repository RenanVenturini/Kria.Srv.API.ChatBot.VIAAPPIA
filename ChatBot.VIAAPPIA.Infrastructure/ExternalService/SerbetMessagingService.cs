using ChatBot.VIAAPPIA.Core.Interface;
using ChatBot.VIAAPPIA.Infrastructure.ExternalService.DTOs;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace ChatBot.VIAAPPIA.Infrastructure.ExternalService;

public class SerbetMessagingService : IMessagingService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SerbetMessagingService> _logger;

    public SerbetMessagingService(HttpClient httpClient, ILogger<SerbetMessagingService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<bool> EnviarMensagemUsuarioAsync(
            string idAtendimento,
            string mensagem)
    {
        if (string.IsNullOrWhiteSpace(idAtendimento))
            throw new ArgumentException("O ID do atendimento é obrigatório.", nameof(idAtendimento));

        if (string.IsNullOrWhiteSpace(mensagem))
            throw new ArgumentException("A mensagem é obrigatória.", nameof(mensagem));

        var requestPayload = new CCOReplyRequest
        {
            ID_Atendimento = idAtendimento,
            Mensagem = mensagem
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "/portal/send-user-reply-message",
                requestPayload)
                .ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation(
                    "Mensagem enviada com sucesso para o atendimento {IdAtendimento}",
                    idAtendimento);

                return true;
            }

            var statusCode = (int)response.StatusCode;
            var errorContent = await response.Content
                .ReadAsStringAsync()
                .ConfigureAwait(false);

            _logger.LogWarning(
                "Falha ao enviar mensagem para a API Serbet. " +
                "StatusCode: {StatusCode}. Retorno: {Error}",
                statusCode,
                errorContent);

            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao enviar mensagem para o atendimento {IdAtendimento}",
                idAtendimento);

            return false;
        }
    }
}
