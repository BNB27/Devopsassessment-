using Conversioncalculator.Data;
using Conversioncalculator.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Conversioncalculator.Controllers
{


        [ApiController]
        [Route("api/[controller]")]
        public class ConversionController : ControllerBase
        {
            private readonly AppDBContext _context;

            public ConversionController(AppDBContext context)
            {
                _context = context;
            }

            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var con = await _context.Convertlist.ToListAsync();
                return Ok(con);
            }

            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var con = await _context.Convertlist.FindAsync(id);
                if (con == null)
                {
                    return NotFound();
                }
                return Ok(con);
            }

            [HttpPost]
            public async Task<IActionResult> Create([FromBody] Convertae conv)
            {
                _context.Convertlist.Add(conv);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = conv.conid }, conv);
            }

            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, [FromBody] Convertae convs)
            {
                var con = await _context.Convertlist.FindAsync(id);
                if (con == null)
                {
                    return NotFound();
                }
                con.convcname=convs.convcname;
                con.camount=convs.camount;
                con.ccurrency=convs.ccurrency;
                await _context.SaveChangesAsync();
                return Ok(con);
            }

            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var conv = await _context.Convertlist.FindAsync(id);
                if (conv == null)
                {
                    return NotFound();
                }

                _context.Convertlist.Remove(conv);
                await _context.SaveChangesAsync();
                return Ok(conv);
            }
        }
}
