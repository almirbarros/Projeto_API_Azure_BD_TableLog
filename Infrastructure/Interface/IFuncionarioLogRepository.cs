using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FuncionariosAzure.Entities;

namespace FuncionariosAzure.Infrastructure.Interface
{
    public interface IFuncionarioLogRepository
    {
        Task LogFuncionarioAcaoAsync(Funcionario funcionario, TipoAcao tipoAcao, string partitionKey, string rowKey);
    }
}