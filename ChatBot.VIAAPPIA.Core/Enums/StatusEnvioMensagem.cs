namespace ChatBot.VIAAPPIA.Core.Enums;

public enum StatusEnvioMensagem
{
    Pendente = 1,
    Enviada = 2,
    Fechada = 3, // Usado quando a pesquisa expira (> 24h)
    Erro = 4
}
