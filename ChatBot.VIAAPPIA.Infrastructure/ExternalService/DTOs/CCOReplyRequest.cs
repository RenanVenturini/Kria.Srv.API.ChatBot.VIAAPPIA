namespace ChatBot.VIAAPPIA.Infrastructure.ExternalService.DTOs;

public class CCOReplyRequest
{
    public string Mensagem { get; set; } = string.Empty; // Mensagem para o usuário 
    public string ID_Atendimento { get; set; } = string.Empty;
}
