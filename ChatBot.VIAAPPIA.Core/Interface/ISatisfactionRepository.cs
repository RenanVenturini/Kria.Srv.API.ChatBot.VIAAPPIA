using ChatBot.VIAAPPIA.Core.Entity;

namespace ChatBot.VIAAPPIA.Core.Interface;

public interface ISatisfactionRepository
{
    Task<PesquisaSatisfacao?> ObterPorIdAsync(int id);
    Task<IEnumerable<PesquisaSatisfacao>> ObterPorStatusAsync(int status);
    Task<int> CriarAsync(PesquisaSatisfacao pesquisa);
    Task AtualizarAsync(PesquisaSatisfacao pesquisa);
}
