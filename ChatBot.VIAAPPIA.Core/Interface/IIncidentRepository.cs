using ChatBot.VIAAPPIA.Core.Entity;

namespace ChatBot.VIAAPPIA.Core.Interface;

public interface IIncidentRepository
{
    Task<Ocorrencia?> ObterPorIdAsync(int id);
    Task<Ocorrencia?> ObterPorIdIntegracaoAsync(string idIntegracao);
    Task<int> CriarAsync(Ocorrencia ocorrencia);
    Task AtualizarAsync(Ocorrencia ocorrencia);
    Task<IEnumerable<Ocorrencia>> ObterAtendimentosAtivosAsync();
}
