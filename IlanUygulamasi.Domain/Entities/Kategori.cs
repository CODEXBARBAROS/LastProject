namespace IlanUygulamasi.Domain.Entities;

public class Kategori
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;

    public ICollection<Ilan> Ilanlar { get; set; } = new List<Ilan>();
}
