using IlanUygulamasi.API.Services;
using IlanUygulamasi.Domain.Entities;
using IlanUygulamasi.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IlanUygulamasi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IlanController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public IlanController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET api/ilan
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var ilanlar = await _context.Ilanlar.ToListAsync();
        return Ok(ilanlar);
    }

    // GET api/ilan/5
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var ilan = await _context.Ilanlar.FindAsync(id);
        if (ilan == null) return NotFound();
        return Ok(ilan);
    }

    // POST api/ilan
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Ilan ilan)
    {
        _context.Ilanlar.Add(ilan);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = ilan.Id }, ilan);
    }

    // PUT api/ilan/5
    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Ilan ilan)
    {
        if (id != ilan.Id) return BadRequest();

        _context.Entry(ilan).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE api/ilan/5
    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ilan = await _context.Ilanlar.FindAsync(id);
        if (ilan == null) return NotFound();

        _context.Ilanlar.Remove(ilan);
        await _context.SaveChangesAsync();

        return NoContent();
    }
    // Test endpoint for encryption service
    [HttpPost("encrypt")]
    public IActionResult EncryptTest([FromServices] EncryptionService encryptionService, string text)
    {
        var encrypted = encryptionService.Protect(text);
        var decrypted = encryptionService.Unprotect(encrypted);

        return Ok(new { text, encrypted, decrypted });
    }
    // [Authorize]
    [HttpPost("{ilanId}/kategori/{kategoriId}")]
    public async Task<IActionResult> AddKategoriToIlan(int ilanId, int kategoriId)
    {
        var ilan = await _context.Ilanlar.Include(i => i.Kategoriler).FirstOrDefaultAsync(i => i.Id == ilanId);
        var kategori = await _context.Kategoriler.FindAsync(kategoriId);

        if (ilan == null || kategori == null) return NotFound();

        ilan.Kategoriler.Add(kategori);
        await _context.SaveChangesAsync();

        return Ok(ilan);
    }


}
