using ChatBot.VIAAPPIA.Core.Enums;

namespace ChatBot.VIAAPPIA.Core.Entity;

public class MensagemCCO
{
    public int Id { get; set; }
    public int AtendimentoId { get; set; }
    public TipoMensagem TipoMensagem { get; set; }
    public string Texto { get; set; } = string.Empty;
    public StatusEnvioMensagem StatusEnvio { get; set; }
}
