namespace proje123.Models
{
    public class Uye : TemelVarlik
    {
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }

        // Encapsulation (Kapsülleme) yapıldı
        private int _yas;
        public int Yas
        {
            get { return _yas; }
            set
            {
                if (value < 0) _yas = 0;
                else _yas = value;
            }
        }

        public override string BilgiGetir()
        {
            return $"Üye: {AdSoyad} - Yaş: {Yas}";
        }
    }
}