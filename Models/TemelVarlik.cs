using System;

namespace proje123.Models
{
    public abstract class TemelVarlik
    {
        public int Id { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        // Polymorphism (Çok biçimlilik) için ezilebilir metot
        public virtual string BilgiGetir()
        {
            return $"Sistem Kayıt No: {Id}";
        }
    }
}