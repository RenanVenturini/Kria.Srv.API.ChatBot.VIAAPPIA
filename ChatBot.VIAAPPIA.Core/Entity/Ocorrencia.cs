namespace ChatBot.VIAAPPIA.Core.Entity;

public class Ocorrencia
{
    public int Id { get; set; }
    public string IdIntegracao { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
    public string TipoAtendimento { get; set; } = string.Empty;
    public string NomeUsuario { get; set; } = string.Empty;
    public string TelefoneUsuario { get; set; } = string.Empty;
    public string? TipoVeiculo { get; set; }
    public string? MarcaVeiculo { get; set; }
    public string? ModeloVeiculo { get; set; }
    public string? PlacaVeiculo { get; set; }
    public string? CorVeiculo { get; set; }
    public int? AnoVeiculo { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public DateTime DataAbertura { get; set; }
    public DateTime? DataFechamento { get; set; }
    public int Status { get; set; } // 1=Aberta, 2=Em atendimento, 3=Fechada
}
