using ChatBot.VIAAPPIA.Core.Entity;
using ChatBot.VIAAPPIA.Core.Enums;

namespace ChatBot.VIAAPPIA.Core.Interface;

public interface IKcorRepository
{
    Task<IEnumerable<AtendimentoCCO>> ObterAtendimentosAtivosAsync();
    Task<IEnumerable<MensagemCCO>> ObterMensagensPendentesPorAtendimentoAsync(int atendimentoId);
    Task AtualizarStatusMensagemAsync(int mensagemId, StatusEnvioMensagem status, string? detalheErro = null);
}
