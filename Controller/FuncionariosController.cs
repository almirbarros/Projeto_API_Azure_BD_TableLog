using FuncionariosAzure.Entities;
using FuncionariosAzure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace FuncionariosAzure.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class FuncionariosController : ControllerBase
    {
        private readonly IFuncionarioRepository _repo;
        private readonly IFuncionarioLogRepository _log;

        public FuncionariosController(IFuncionarioRepository repo, IFuncionarioLogRepository log)
        {
            _repo = repo;
            _log = log;
        }

        [HttpPost("Incluir")]
        public async Task<ActionResult<Funcionario>> Post(Funcionario func)
        {
            var result = await _repo.AddAsync(func);
            // await _log.LogFuncionarioAcaoAsync(func, TipoAcao.Inclusao, func.Departamento, Guid.NewGuid().ToString());
            await _log.LogFuncionarioAcaoAsync(func, TipoAcao.Inclusao, func.Departamento, Guid.NewGuid().ToString());
            return Ok(result);
        }

        [HttpPut("Atualizar/{id}")]
        public async Task<IActionResult> Put(int id, Funcionario func)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Nome = func.Nome;
            existing.Cargo = func.Cargo;
            existing.Endereco = func.Endereco;
            existing.Ramal = func.Ramal;
            existing.EmailProfissional = func.EmailProfissional;
            existing.Departamento = func.Departamento;
            existing.Salario = func.Salario;
            existing.DataAdmissao = func.DataAdmissao;

            await _repo.UpdateAsync(existing);
            //await _log.LogFuncionarioAcaoAsync(existing, TipoAcao.Atualizacao, existing.Departamento, Guid.NewGuid().ToString());
            await _log.LogFuncionarioAcaoAsync(existing, TipoAcao.Atualizacao, existing.Departamento, Guid.NewGuid().ToString());
            return NoContent();
        }
        [HttpDelete("Deletar/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            await _repo.DeleteAsync(id);
            // await _log.LogFuncionarioAcaoAsync(existing, TipoAcao.Exclusao, existing.Departamento, Guid.NewGuid().ToString());
            await _log.LogFuncionarioAcaoAsync(existing, TipoAcao.Remocao, existing.Departamento, Guid.NewGuid().ToString());
            return NoContent();
        }

        [HttpGet("ListarTodosFuncionarios")]
        public async Task<ActionResult<IEnumerable<Funcionario>>> Get()
        {
            var result = await _repo.GetAllAsync();
            return Ok(result);
        }

    }
}