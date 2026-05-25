using Chatbot.VIAAPPIA.Application.Service;

namespace Kria.Srv.ChatBot;


public class Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Serviço de Mensageria CCO Iniciado às: {time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();

                var processarService = scope.ServiceProvider.GetRequiredService<ProcessarMensagensCCOService>();

                await processarService.ProcessarPendentesAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro crítico no ciclo principal do Worker.");
            }

            await Task.Delay(2000, stoppingToken);
        }
    }
}
