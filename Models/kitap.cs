namespace proje123.Models
{
    public class Kitap : TemelVarlik // Inheritance (Kalıtım) yapıldı
    {
        public string KitapAdi { get; set; }
        public string Yazar { get; set; }
        public int SayfaSayisi { get; set; }
        public int YayinYili { get; set; }

        // Polymorphism (Çok biçimlilik) uygulandı
        public override string BilgiGetir()
        {
            return $"Kitap: {KitapAdi} ({YayinYili})";
        }
    }
}