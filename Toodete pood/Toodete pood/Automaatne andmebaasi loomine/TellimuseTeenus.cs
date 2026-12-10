namespace Automaatne_andmebaasi_loomine
{
    public interface IEpostiTeenus
    {
        void Saada(string aadress, string sisu);
    }

    public class TellimuseTeenus
    {
        private readonly IEpostiTeenus _epostiTeenus;

        public TellimuseTeenus(IEpostiTeenus epostiTeenus)
        {
            _epostiTeenus = epostiTeenus;
        }

        public void Kinnita(string aadress, decimal summa)
        {
            if (summa <= 0)
                return;

            _epostiTeenus.Saada(aadress, $"Tellimus on kinnitatud. Summa: {summa:0.00} €");
        }
    }
}
