namespace ChatBot.VIAAPPIA.Core.Entity;

public class PesquisaSatisfacao
{
    public int Id { get; set; }
    public int? ProcessoId { get; set; }
    public int? OcorrenciaId { get; set; }
    public string LinkPesquisa { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public DateTime DataEnvio { get; set; }
    public DateTime? DataExpiracao { get; set; }
    public bool Respondida { get; set; }
    public DateTime? DataResposta { get; set; }
    public int Status { get; set; } // 1=Pendente, 2=Enviada, 3=Respondida, 4=Expirada
}
