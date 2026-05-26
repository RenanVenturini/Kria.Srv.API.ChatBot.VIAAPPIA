using ChatBot.VIAAPPIA.Core.Entity;

namespace ChatBot.VIAAPPIA.Core.Interface;

public interface IChatMessageRepository
{
    Task<MensagemChat?> ObterPorIdAsync(int id);
    Task<IEnumerable<MensagemChat>> ObterPorOcorrenciaAsync(int ocorrenciaId);
    Task<int> CriarAsync(MensagemChat mensagem);
    Task AtualizarStatusAsync(int id, int status);
}
