using GlobalBankApi.Data;
using GlobalBankApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace GlobalBankApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AbrirConta([FromBody] ContaBancaria conta)
        {
            if (conta.Saldo < 0)
            {
                return BadRequest("O saldo inicial não pode ser negativo para contas internacionais.");
            }

            _context.ContasBancarias.Add(conta);
            _context.SaveChanges();

            return CreatedAtAction(nameof(ListarContas), new { id = conta.Id }, conta);
        }

        [HttpGet]
        public IActionResult ListarContas()
        {
            var contas = _context.ContasBancarias.ToList();
            return Ok(contas);
        }
    }
}