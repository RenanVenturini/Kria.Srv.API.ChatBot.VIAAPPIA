namespace ChatBot.VIAAPPIA.Core.Interface;

public interface IEmailService
{
    Task<bool> EnviarEmailAsync(string destinatario, string assunto, string corpo, bool ehHtml = true);
}
