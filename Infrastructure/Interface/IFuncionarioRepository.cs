using FuncionariosAzure.Entities;

namespace FuncionariosAzure.Infrastructure.Interface
{
    public interface IFuncionarioRepository
    {
        Task<Funcionario> AddAsync(Funcionario func);
        Task<Funcionario?> GetByIdAsync(int id);
        Task UpdateAsync(Funcionario func);
        Task DeleteAsync(int id);
        Task<List<Funcionario>> GetAllAsync();
    }
}