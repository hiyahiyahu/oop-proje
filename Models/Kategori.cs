namespace proje123.Models
{
    public class Kategori : TemelVarlik
    {
        public string KategoriAdi { get; set; }
        public string Aciklama { get; set; }

        public override string BilgiGetir()
        {
            return $"Kategori: {KategoriAdi}";
        }
    }
}