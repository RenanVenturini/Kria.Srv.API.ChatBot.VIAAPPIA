using System.Data;
using Dapper;
using ChatBot.VIAAPPIA.Core.Entity;
using ChatBot.VIAAPPIA.Core.Enums;
using ChatBot.VIAAPPIA.Core.Interface;
using Microsoft.Extensions.Configuration;
using System.Data.Common;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;

namespace Chatbot.VIAAPPIA.Infrastructure.Repository;

public class KcorRepository : IKcorRepository
{
    private readonly string _connectionString;
    private readonly ILogger<AtendimentoCCO> _logger;

    public KcorRepository(IConfiguration configuration, ILogger<AtendimentoCCO> logger)
    {
        _connectionString = configuration.GetConnectionString("KcorDb") ?? throw new ArgumentNullException("KcorDb");
        _logger = logger;
    }

    public async Task<IEnumerable<AtendimentoCCO>> ObterAtendimentosAtivosAsync()
    {
        try
        {
            using IDbConnection db = new OracleConnection(_connectionString);

            string sql = @"
                SELECT 
                    ID_Notificacao AS Id, 
                    ID_Integracao AS IdIntegracao, 
                    Telefone_Usuario AS TelefoneUsuario, 
                    Data_Notificacao AS DataAbertura 
                FROM TabCOMNotificacoes 
                WHERE (Status_Integracao <> 'CLOSED' OR Status_Integracao IS NULL)
                  AND Status_Notificacao = 1";

            return await db.QueryAsync<AtendimentoCCO>(sql);
        }
        catch (DbException ex)
        {
            _logger.LogError(ex,
                "Erro de banco de dados ao executar operação. Mensagem: {Mensagem}",
                ex.Message);

            throw new Exception(
                "Ocorreu um erro ao acessar o banco de dados. Tente novamente mais tarde.",
                ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado na aplicação.");
            throw;
        }
    }

    public async Task<IEnumerable<MensagemCCO>> ObterMensagensPendentesPorAtendimentoAsync(int atendimentoId)
    {
        try
        {
            using IDbConnection db = new OracleConnection(_connectionString);

            string sql = @"
                    SELECT 
                        ID_Mensagem AS Id, 
                        ID_Notificacao AS AtendimentoId, 
                        Tipo_Mensagem AS TipoMensagem, 
                        Mensagem AS Texto, 
                        Status_Envio AS StatusEnvio 
                    FROM TabCOMMensagens 
                    WHERE ID_Notificacao = :AtendimentoId 
                      AND Status_Envio = :StatusPendente";

            return await db.QueryAsync<MensagemCCO>(sql, new { AtendimentoId = atendimentoId, StatusPendente = (int)StatusEnvioMensagem.Pendente });
        }
        catch (DbException ex)
        {
            _logger.LogError(ex,
                "Erro de banco de dados ao executar operação. Mensagem: {Mensagem}",
                ex.Message);

            throw new Exception(
                "Ocorreu um erro ao acessar o banco de dados. Tente novamente mais tarde.",
                ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado na aplicação.");
            throw;
        }
    }

    public async Task AtualizarStatusMensagemAsync(int mensagemId, StatusEnvioMensagem status, string? detalheErro = null)
    {
        try
        {
            using IDbConnection db = new OracleConnection(_connectionString);

            string sql = @"
                    UPDATE TabCOMMensagens 
                    SET Status_Envio = :Status, 
                        Data_Envio = SYSDATE
                    WHERE ID_Mensagem = :Id";

            await db.ExecuteAsync(sql, new { Id = mensagemId, Status = (int)status });
        }
        catch (DbException ex)
        {
            _logger.LogError(ex,
                "Erro de banco de dados ao executar operação. Mensagem: {Mensagem}",
                ex.Message);

            throw new Exception(
                "Ocorreu um erro ao acessar o banco de dados. Tente novamente mais tarde.",
                ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro inesperado na aplicação.");
            throw;
        }
    }
}