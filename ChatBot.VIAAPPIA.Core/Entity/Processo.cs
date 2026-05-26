namespace ChatBot.VIAAPPIA.Core.Entity;

public class Processo
{
    public int Id { get; set; }
    public string CodProcesso { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TipoProcesso { get; set; } = string.Empty;
    public string Detalhe { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
    public int Status { get; set; } // 1=Aberto, 2=Em andamento, 3=Fechado
}
