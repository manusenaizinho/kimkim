using Atividade_16._09.Context;
using Microsoft.AspNetCore.Mvc;
// using Atividade_16._09.Models; // Add this line or replace with the correct namespace for Contato
using atividade.Models; // Replace with the actual namespace where Contato is defined
// using atividade.Data; // Removed because 'Data' namespace does not exist in 'atividade'

namespace atividade.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly AgendaContext _context;
        public ContatoController(AgendaContext context)
        {
            _context = context;
        }
        [HttpPost]
        public IActionResult Create(Contato contato)
        {
            _context.Add(contato);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = contato.Id },
                contato
            );
        }

        [HttpGet("{id}")]
        public IActionResult ObterPorId(int id)
        {
            var contato = _context.Contatos.Find(id);
            if (contato == null)
            {
                return NotFound();
            }
            return Ok(contato);
        }
        
    }
}