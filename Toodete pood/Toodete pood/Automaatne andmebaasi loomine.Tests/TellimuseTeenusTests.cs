using Moq;
using Automaatne_andmebaasi_loomine;

namespace Automaatne_andmebaasi_loomine.Tests;

public class TellimuseTeenusTests
{
    [Fact]
    public void Kinnita_PositiivneSumma_SaadabKirjaYheKorra()
    {
        var mock = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(mock.Object);

        teenus.Kinnita("mari@example.com", 25.50m);

        mock.Verify(e => e.Saada("mari@example.com", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public void Kinnita_SummaNull_EiSaadaKirja()
    {
        var mock = new Mock<IEpostiTeenus>();
        var teenus = new TellimuseTeenus(mock.Object);

        teenus.Kinnita("mari@example.com", 0m);

        mock.Verify(e => e.Saada(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}
