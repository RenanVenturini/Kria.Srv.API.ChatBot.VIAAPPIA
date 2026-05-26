namespace ChatBot.VIAAPPIA.Core.Interface;

public interface ISatisfactionLinkService
{
    string GerarLinkPesquisa(int processoId, string email);
    string GerarLinkPesquisaOcorrencia(int ocorrenciaId, string email);
}
