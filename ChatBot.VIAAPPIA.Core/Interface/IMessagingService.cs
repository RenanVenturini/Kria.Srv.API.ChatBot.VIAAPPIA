namespace ChatBot.VIAAPPIA.Core.Interface;

public interface IMessagingService
{
    Task<bool> EnviarMensagemUsuarioAsync(string idAtendimento, string mensagem);
}
