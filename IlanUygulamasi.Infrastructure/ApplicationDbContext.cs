using IlanUygulamasi.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IlanUygulamasi.Infrastructure;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Ilan> Ilanlar { get; set; }
    public DbSet<Kategori> Kategoriler { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Ilan>()
            .HasMany(i => i.Kategoriler)
            .WithMany(k => k.Ilanlar)
            .UsingEntity(j => j.ToTable("IlanKategorileri"));
    }


}
