using GlobalBankApi.Data;
using GlobalBankApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace GlobalBankApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransacoesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult RegistrarTransacao([FromBody] Transacao transacao)
        {
            var conta = _context.ContasBancarias.FirstOrDefault(c => c.Id == transacao.ContaId);

            if (conta == null)
            {
                return NotFound("Conta não encontrada.");
            }

            if (transacao.Valor <= 0)
            {
                return BadRequest("O valor da transação deve ser maior que zero.");
            }

            if (transacao.Tipo.Equals("Saque", StringComparison.OrdinalIgnoreCase))
            {
                if (transacao.Valor > conta.Saldo)
                {
                    return Conflict("Saldo Insuficiente");
                }

                conta.Saldo -= transacao.Valor;
            }
            else if (transacao.Tipo.Equals("Deposito", StringComparison.OrdinalIgnoreCase))
            {
                conta.Saldo += transacao.Valor;
            }
            else
            {
                return BadRequest("Tipo de transação inválido. Use 'Deposito' ou 'Saque'.");
            }

            transacao.DataTransacao = DateTime.Now;

            _context.Transacoes.Add(transacao);
            _context.SaveChanges();

            if (transacao.Valor > 10000)
            {
                Console.WriteLine($"🚩 ALERTA DE SEGURANÇA: Transação de alto valor detectada para a conta {conta.NumeroConta}!");
            }

            return Ok(new
            {
                Mensagem = "Transação registrada com sucesso.",
                NovoSaldo = conta.Saldo
            });
        }

        [HttpGet("extrato/{contaId}")]
        public IActionResult Extrato(int contaId)
        {
            var conta = _context.ContasBancarias.FirstOrDefault(c => c.Id == contaId);

            if (conta == null)
            {
                return NotFound("Conta não encontrada.");
            }

            var transacoes = _context.Transacoes
                .Where(t => t.ContaId == contaId)
                .OrderBy(t => t.DataTransacao)
                .ToList();

            return Ok(transacoes);
        }
    }
}