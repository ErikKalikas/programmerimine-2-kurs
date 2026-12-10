using Automaatne_andmebaasi_loomine;

namespace Automaatne_andmebaasi_loomine.Tests;

public class HinnaKalkulaatorTests
{
    // [Fact] - see meetod on test (public void, parameetriteta)
    [Fact]
    public void ArvutaLopphind_IlmaAllahindluseta_KorrutabHinnaKogusega()
    {
        // Arrange
        var kalkulaator = new HinnaKalkulaator();

        // Act
        decimal tulemus = kalkulaator.ArvutaLopphind(2.50m, 4);

        // Assert: Assert.Equal(oodatav, tegelik), järjekord on oluline
        Assert.Equal(10.00m, tulemus);
    }

    [Fact]
    public void ArvutaLopphind_KymneProtsendiAllahindlusega_VahendabHinda()
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.ArvutaLopphind(20m, 3, 10);

        Assert.Equal(54.00m, tulemus);   // 60 - 10% = 54
    }

    [Fact]
    public void ArvutaLopphind_NegatiivneKogus_ViskabErindi()
    {
        var kalkulaator = new HinnaKalkulaator();

        // Assert.Throws<T> - meetod peab viskama täpselt T tüüpi erindi, väljakutse antakse lambdana
        Assert.Throws<ArgumentException>(() => kalkulaator.ArvutaLopphind(10m, -1));
    }

    // [Theory] + [InlineData] - üks test mitme andmekomplektiga, iga rida on eraldi test.
    // decimal ei saa olla atribuudis, sellepärast antakse double ja teisendatakse (decimal)-ks
    [Theory]
    [InlineData(100.0, 1, 0, 100.0)]    // allahindlust pole
    [InlineData(100.0, 1, 50, 50.0)]    // tavaline juhtum
    [InlineData(100.0, 1, 100, 0.0)]    // ülemine piir
    [InlineData(19.99, 3, 10, 53.97)]   // ümardamine: 53.973 -> 53.97
    public void ArvutaLopphind_ErinevadAllahindlused_ArvutabOigesti(
        double hind, int kogus, int protsent, double oodatav)
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.ArvutaLopphind((decimal)hind, kogus, protsent);

        Assert.Equal((decimal)oodatav, tulemus);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ArvutaLopphind_ProtsentValjaspoolVahemikku_ViskabErindi(int protsent)
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => kalkulaator.ArvutaLopphind(10m, 1, protsent));
    }

    // Harjutus 1
    [Theory]
    [InlineData(10.0, 0)]    // kogus 0
    [InlineData(-1.0, 1)]    // negatiivne hind
    public void ArvutaLopphind_KogusNullVoiHindNegatiivne_ViskabErindi(double hind, int kogus)
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentException>(() => kalkulaator.ArvutaLopphind((decimal)hind, kogus));
    }

    [Fact]
    public void ArvutaLopphind_HindNull_OnLubatud()
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.ArvutaLopphind(0m, 3);

        Assert.Equal(0m, tulemus);
    }

    // Harjutus 2
    [Theory]
    [InlineData(10.0, 0, 10.0)]       // alumine piir, km-i pole
    [InlineData(10.0, 24, 12.4)]      // Eesti käibemaks
    [InlineData(19.99, 24, 24.79)]    // ümardamine: 24.7876 -> 24.79
    [InlineData(10.0, 100, 20.0)]     // ülemine piir
    public void LisaKaibemaks_ErinevadMaarad_ArvutabOigesti(double netohind, int maar, double oodatav)
    {
        var kalkulaator = new HinnaKalkulaator();

        decimal tulemus = kalkulaator.LisaKaibemaks((decimal)netohind, maar);

        Assert.Equal((decimal)oodatav, tulemus);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void LisaKaibemaks_ViganeMaar_ViskabErindi(int maar)
    {
        var kalkulaator = new HinnaKalkulaator();

        Assert.Throws<ArgumentOutOfRangeException>(() => kalkulaator.LisaKaibemaks(10m, maar));
    }
}
