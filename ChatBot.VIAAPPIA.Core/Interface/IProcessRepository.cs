using ChatBot.VIAAPPIA.Core.Entity;
using ChatBot.VIAAPPIA.Core.Enums;

namespace ChatBot.VIAAPPIA.Core.Interface;

public interface IProcessRepository
{
    Task<Processo?> ObterPorIdAsync(int id);
    Task<Processo?> ObterPorCodigoAsync(string codProcesso);
    Task<int> CriarAsync(Processo processo);
    Task AtualizarAsync(Processo processo);
    Task<bool> DeletarAsync(int id);
}
