namespace IlanUygulamasi.Domain.Entities;

public class Ilan
{
    public int Id { get; set; }
    public string Baslik { get; set; } = string.Empty;
    public string Aciklama { get; set; } = string.Empty;
    public decimal Fiyat { get; set; }
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;

    public string UserId { get; set; } = string.Empty;
    public ICollection<Kategori> Kategoriler { get; set; } = new List<Kategori>();

}
