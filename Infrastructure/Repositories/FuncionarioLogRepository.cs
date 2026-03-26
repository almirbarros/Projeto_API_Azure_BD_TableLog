using Azure.Data.Tables;
using FuncionariosAzure.Entities;
using FuncionariosAzure.Infrastructure.Interface;

namespace FuncionariosAzure.Infrastructure.Repositories
{
    public class FuncionarioLogRepository : IFuncionarioLogRepository
    {
        private readonly TableClient _tableClient;

        public FuncionarioLogRepository(IConfiguration configuration)
        {
            _tableClient = new TableClient(
                configuration["AzureTableStorage:SAConnectionString"], configuration["AzureTableStorage:AzureTableName"]);
            _tableClient.CreateIfNotExists();
        }

        public async Task LogFuncionarioAcaoAsync(Funcionario funcionario, TipoAcao tipoAcao, string partitionKey, string rowKey)
        {
            var funcionarioLog = new FuncionarioLog(funcionario, tipoAcao, partitionKey, rowKey);
            await _tableClient.AddEntityAsync(funcionarioLog);
        }
    }
}