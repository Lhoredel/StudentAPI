using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentInformationAPI.Data;
using StudentInformationAPI.Models;

namespace StudentInformationAPI.Controllers
{
    public class SectionsController : Controller
    {
        [ApiController]
        [Route("api/[controller]")]
        public class CoursesController : Controller
        {
            private readonly ApplicationDbContext _context;

            public CoursesController(ApplicationDbContext context)
            {
                _context = context;
            }
            [HttpGet]
            public async Task<ActionResult<IEnumerable<Section>>> GetSections()
            {
                return await _context.Sections.ToListAsync();
            }
            [HttpGet("{id}")]
            public async Task<ActionResult<Section>> GetSection(Guid id)
            {
                var section = await _context.Sections.FindAsync(id);
                if (section == null)
                {
                    return NotFound();
                }
                return section;
            }
            [HttpPost]
            public async Task<ActionResult<Section>> CreateSection(Section section)
            {
                _context.Sections.Add(section);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetSections), new { id = section.SectionId }, section);
            }
            [HttpPut("{id}")]
            public async Task<IActionResult> UpdateSection(Guid id, Section section)
            {
                if (id != section.SectionId)
                {
                    return BadRequest();
                }
                _context.Entry(section).State = EntityState.Modified;
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Sections.Any(e => e.SectionId == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return NoContent();
            }
            [HttpDelete("{id}")]
            public async Task<IActionResult> DeleteSection(Guid id)
            {
                var section = await _context.Sections.FindAsync(id);
                if (section == null)
                {
                    return NotFound();
                }
                _context.Sections.Remove(section);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }
    }
}
