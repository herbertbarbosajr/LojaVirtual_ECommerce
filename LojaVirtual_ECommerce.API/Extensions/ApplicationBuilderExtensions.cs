using LojaVirtual_ECommerce.Infrastructure.Data;
using Npgsql;
using Microsoft.EntityFrameworkCore;

namespace LojaVirtual_ECommerce.API.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static async Task CheckDatabaseConnection(this IApplicationBuilder app, ILogger logger)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var maxAttempts = 10;
            var delay = TimeSpan.FromSeconds(3);

            for (int i = 0; i < maxAttempts; i++)
            {
                try
                {
                    logger.LogInformation("Tentativa {Attempt} de {MaxAttempts} para conectar ao banco de dados", i + 1, maxAttempts);
                    
                    var connection = dbContext.Database.GetDbConnection();
                    await connection.OpenAsync();
                    
                    if (connection.State == System.Data.ConnectionState.Open)
                    {
                        logger.LogInformation("Conex�o estabelecida com sucesso");
                        await connection.CloseAsync();
                        return;
                    }
                }
                catch (NpgsqlException ex)
                {
                    logger.LogError(ex, "Erro SQL na tentativa {Attempt}: {Message}", i + 1, ex.Message);
                    
                    if (i == maxAttempts - 1)
                        throw;

                    logger.LogInformation("Aguardando {Delay} segundos antes da pr�xima tentativa", delay.TotalSeconds);
                    await Task.Delay(delay);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Erro n�o-SQL na tentativa {Attempt}: {Message}", i + 1, ex.Message);
                    
                    if (i == maxAttempts - 1)
                        throw;

                    logger.LogInformation("Aguardando {Delay} segundos antes da pr�xima tentativa", delay.TotalSeconds);
                    await Task.Delay(delay);
                }
            }
        }

        public static async Task MigrateDatabaseAsync(this IApplicationBuilder app, ILogger logger)
        {
            try
            {
                using var scope = app.ApplicationServices.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                
                logger.LogInformation("Iniciando processo de migra��o");
                await dbContext.Database.MigrateAsync();
                await dbContext.Database.EnsureCreatedAsync();
                logger.LogInformation("Migra��o conclu�da com sucesso");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Erro durante a migra��o do banco de dados");
                throw;
            }
        }

    }
}