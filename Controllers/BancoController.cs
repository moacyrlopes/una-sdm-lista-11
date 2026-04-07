using GlobalBankApi.Data;
using Microsoft.AspNetCore.Mvc;

namespace GlobalBankApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BancoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BancoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("dashboard")]
        public IActionResult Dashboard()
        {
            var patrimonioTotal = _context.ContasBancarias.Sum(c => c.Saldo);
            var quantidadeTotalTransacoes = _context.Transacoes.Count();

            return Ok(new
            {
                PatrimonioTotal = patrimonioTotal,
                QuantidadeTotalTransacoes = quantidadeTotalTransacoes
            });
        }
    }
}