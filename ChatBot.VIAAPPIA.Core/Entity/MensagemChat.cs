using ChatBot.VIAAPPIA.Core.Enums;

namespace ChatBot.VIAAPPIA.Core.Entity;

public class MensagemChat
{
    public int Id { get; set; }
    public int OcorrenciaId { get; set; }
    public string Remetente { get; set; } = string.Empty; // "usuario" ou "operador"
    public string Mensagem { get; set; } = string.Empty;
    public DateTime DataEnvio { get; set; }
    public StatusEnvioMensagem StatusEnvio { get; set; }
}
