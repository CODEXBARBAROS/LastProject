using IlanUygulamasi.Domain.Entities;
using IlanUygulamasi.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IlanUygulamasi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KategoriController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public KategoriController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/kategori
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var kategoriler = await _context.Kategoriler.ToListAsync();
        return Ok(kategoriler);
    }

    // GET: api/kategori/5
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori == null) return NotFound();

        return Ok(kategori);
    }

    // POST: api/kategori
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Kategori kategori)
    {
        _context.Kategoriler.Add(kategori);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = kategori.Id }, kategori);
    }

    // PUT: api/kategori/5
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Kategori kategori)
    {
        if (id != kategori.Id) return BadRequest();

        _context.Entry(kategori).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/kategori/5
    // [Authorize(Policy = "AdminOnly")] // sadece admin silebilir
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var kategori = await _context.Kategoriler.FindAsync(id);
        if (kategori == null) return NotFound();

        _context.Kategoriler.Remove(kategori);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
