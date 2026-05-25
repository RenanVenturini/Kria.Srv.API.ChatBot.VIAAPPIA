namespace ChatBot.VIAAPPIA.Core.Entity;

public class AtendimentoCCO
{
    public int Id { get; set; }
    public string IdIntegracao { get; set; } = string.Empty; 
    public string TelefoneUsuario { get; set; } = string.Empty;
    public DateTime DataAbertura { get; set; }
}
