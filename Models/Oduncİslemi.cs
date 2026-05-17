using System;

namespace proje123.Models
{
    public class OduncIslemi : TemelVarlik
    {
        public int KitapId { get; set; }
        public int UyeId { get; set; }
        public DateTime TeslimTarihi { get; set; }

        public override string BilgiGetir()
        {
            return $"Ödünç İşlemi - Teslim: {TeslimTarihi.ToShortDateString()}";
        }
    }
}