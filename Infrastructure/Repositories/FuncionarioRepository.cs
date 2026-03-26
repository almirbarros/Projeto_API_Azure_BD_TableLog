using FuncionariosAzure.Entities;
using FuncionariosAzure.Infrastructure.Data;
using FuncionariosAzure.Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;

namespace FuncionariosAzure.Infrastructure.Repositories
{
    public class FuncionarioRepository : IFuncionarioRepository
    {
        private readonly AppDbContext _context;
        public FuncionarioRepository(AppDbContext context) => _context = context;

        public async Task<Funcionario> AddAsync(Funcionario func)
        {
            _context.Funcionarios.Add(func);
            await _context.SaveChangesAsync();
            return func;
        }

        public async Task<Funcionario?> GetByIdAsync(int id) =>
            await _context.Funcionarios.FindAsync(id);

        public async Task UpdateAsync(Funcionario func)
        {
            _context.Entry(func).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var func = await _context.Funcionarios.FindAsync(id);
            if (func != null)
            {
                _context.Funcionarios.Remove(func);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Funcionario>> GetAllAsync()
        {
            return await _context.Funcionarios.ToListAsync();
        }

    }
}