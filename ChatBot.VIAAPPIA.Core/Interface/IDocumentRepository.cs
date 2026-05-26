using ChatBot.VIAAPPIA.Core.Entity;

namespace ChatBot.VIAAPPIA.Core.Interface;

public interface IDocumentRepository
{
    Task<Documento?> ObterPorIdAsync(int id);
    Task<IEnumerable<Documento>> ObterPorProcessoAsync(int processoId);
    Task<int> CriarAsync(Documento documento);
    Task<bool> DeletarAsync(int id);
}
