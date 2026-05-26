namespace ChatBot.VIAAPPIA.Core.Entity;

public class Documento
{
    public int Id { get; set; }
    public int ProcessoId { get; set; }
    public string NomeArquivo { get; set; } = string.Empty;
    public string Caminho { get; set; } = string.Empty;
    public long TamanhoBytes { get; set; }
    public string TipoMime { get; set; } = string.Empty;
    public DateTime DataUpload { get; set; }
}
