using ChatBot.VIAAPPIA.Core.Entity;
using ChatBot.VIAAPPIA.Core.Enums;
using ChatBot.VIAAPPIA.Core.Interface;
using Microsoft.Extensions.Logging;

namespace Chatbot.VIAAPPIA.Application.Service;

public class ProcessarMensagensCCOService
{
    private readonly IKcorRepository _repository; 
    private readonly IMessagingService _messagingService;
    private readonly ILogger<ProcessarMensagensCCOService> _logger; 
    public ProcessarMensagensCCOService(
        IKcorRepository repository,
        IMessagingService messagingService,
        ILogger<ProcessarMensagensCCOService> logger)
    {
        _repository = repository;
        _messagingService = messagingService;
        _logger = logger;
    }

    public async Task ProcessarPendentesAsync()
    {
        var atendimentos = await _repository.ObterAtendimentosAtivosAsync();

        foreach (var atendimento in atendimentos)
        {
            var mensagensPendentes = await _repository.ObterMensagensPendentesPorAtendimentoAsync(atendimento.Id);

            if (!mensagensPendentes.Any())
                continue;

            var pesquisas = mensagensPendentes.Where(m => m.TipoMensagem == TipoMensagem.PesquisaSatisfacao).ToList();
            foreach (var pesquisa in pesquisas)
            {
                var horasEmAberto = (DateTime.Now - atendimento.DataAbertura).TotalHours;

                if (horasEmAberto < 24)
                {
                    bool sucesso = await _messagingService.EnviarMensagemUsuarioAsync(atendimento.IdIntegracao, pesquisa.Texto);
                    if (sucesso) await _repository.AtualizarStatusMensagemAsync(pesquisa.Id, StatusEnvioMensagem.Enviada);
                }
                else
                {
                    await _repository.AtualizarStatusMensagemAsync(pesquisa.Id, StatusEnvioMensagem.Fechada);
                }
            }

            // Processar Mensagens Normais de Chat
            var mensagensNormais = mensagensPendentes.Where(m => m.TipoMensagem != TipoMensagem.PesquisaSatisfacao).ToList();
            foreach (var mensagem in mensagensNormais)
            {
                bool sucesso = await _messagingService.EnviarMensagemUsuarioAsync(atendimento.IdIntegracao, mensagem.Texto);
                if (sucesso) await _repository.AtualizarStatusMensagemAsync(mensagem.Id, StatusEnvioMensagem.Enviada);
            }
        }
    }
}