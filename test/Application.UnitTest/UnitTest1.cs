public class UnitTestApplication
{
    // PRUEBA 1: PERÍMETRO
    [Theory]
    [InlineData(5, 3, 15)]
    [InlineData(6, 4, 24)]
    [InlineData(8, 2, 16)]
    [InlineData(3, 10, 30)]
    [InlineData(4, 5, 20)]
    [InlineData(10, 1, 10)]
    [InlineData(5, 10, 50)]
    [InlineData(12, 3, 36)]
    [InlineData(20, 2, 40)]
    [InlineData(6, 1, 6)]
    [InlineData(8, 5, 40)]
    [InlineData(7, 7, 49)]
    [InlineData(5, 1, 5)]
    [InlineData(100, 1, 100)]
    [InlineData(9, 3, 27)]
    [InlineData(3, 2, 6)]
    [InlineData(4, 25, 100)]
    [InlineData(5, 20, 100)]
    [InlineData(6, 10, 60)]
    [InlineData(10, 10, 100)]
    public void Perimetro(double lado, int numeroLados, double expected)
    {
        // Arrange
        // Act
        double actual = Figura262E15.Perimetro(lado, numeroLados);
        // Assert
        Assert.Equal(expected, actual, 10);
    }

    // PRUEBA 2: AREA
    [Theory]
    [InlineData(5, 2, 3, 15)]
    [InlineData(6, 3.464, 4, 41.568)]
    [InlineData(8, 2.414, 2, 19.312)]
    [InlineData(3, 2.887, 10, 43.305)]
    [InlineData(4, 2.5, 5, 25)]
    [InlineData(10, 1.5, 1, 7.5)]
    [InlineData(5, 6.882, 10, 172.05)]
    [InlineData(12, 4, 3, 72)]
    [InlineData(20, 6, 2, 120)]
    [InlineData(6, 8.66, 10, 259.8)]
    [InlineData(8, 6, 5, 120)]
    [InlineData(7, 7.2, 7, 176.4)]
    [InlineData(5, 1.376, 2, 6.88)]
    [InlineData(100, 15, 1, 750)]
    [InlineData(9, 4, 3, 54)]
    [InlineData(3, 1.155, 4, 6.93)]
    [InlineData(4, 1, 2, 4)]
    [InlineData(5, 2.753, 4, 27.53)]
    [InlineData(6, 1.732, 2, 10.392)]
    [InlineData(10, 3, 2, 30)]
    public void Area(double lado, double apotema, int numeroLados, double expected)
    {
        // Arrange
        // Act
        double actual = Figura262E15.Area(lado, apotema, numeroLados);
        // Assert
        Assert.Equal(expected, actual, 10);
    }

    // PRUEBA 3: VOLUMEN
    [Theory]
    [InlineData(15, 10, 150)]
    [InlineData(41.568, 2, 83.136)]
    [InlineData(19.312, 10, 193.120)]
    [InlineData(43.305, 2, 86.610)]
    [InlineData(25, 4, 100)]
    [InlineData(7.5, 10, 75)]
    [InlineData(172.050, 1, 172.050)]
    [InlineData(72, 2, 144)]
    [InlineData(120, 0.5, 60)]
    [InlineData(259.8, 2, 519.6)]
    [InlineData(120, 2, 240)]
    [InlineData(176.4, 1, 176.4)]
    [InlineData(6.880, 10, 68.800)]
    [InlineData(750, 0.1, 75)]
    [InlineData(54, 2, 108)]
    [InlineData(6.930, 10, 69.300)]
    [InlineData(4, 5, 20)]
    [InlineData(27.530, 2, 55.060)]
    [InlineData(10.392, 10, 103.920)]
    [InlineData(30, 5, 150)]
    public void Volumen(double area, double altura, double expected)
    {
        // Arrange
        // Act
        double actual = Figura262E15.Volumen(area, altura);
        // Assert
        Assert.Equal(expected, actual, 10);
    }

    // PRUEBA 4: VOLUMEN (Polígono Prisma)
    [Theory]
    [InlineData(5, 3, 2, 10, 150)]
    [InlineData(6, 4, 3.464, 2, 83.136)]
    [InlineData(8, 2, 2.414, 10, 193.120)]
    [InlineData(3, 10, 2.887, 2, 86.610)]
    [InlineData(4, 5, 2.5, 4, 100)]
    [InlineData(10, 1, 1.5, 10, 75)]
    [InlineData(5, 10, 6.882, 1, 172.050)]
    [InlineData(12, 3, 4, 2, 144)]
    [InlineData(20, 2, 6, 0.5, 60)]
    [InlineData(6, 10, 8.66, 2, 519.6)]
    [InlineData(8, 5, 6, 2, 240)]
    [InlineData(7, 7, 7.2, 1, 176.4)]
    [InlineData(5, 2, 1.376, 10, 68.800)]
    [InlineData(100, 1, 15, 0.1, 75)]
    [InlineData(9, 3, 4, 2, 108)]
    [InlineData(3, 4, 1.155, 10, 69.300)]
    [InlineData(4, 2, 1, 5, 20)]
    [InlineData(5, 4, 2.753, 2, 55.060)]
    [InlineData(6, 2, 1.732, 10, 103.920)]
    [InlineData(10, 2, 3, 5, 150)]
    public void Perimetro_Area_Volumen(double lado, int numeroLados, double apotema, double altura, double expected)
    {
        // Arrange
        // Act
        double actual = Figura262E15.Perimetro_Area_Volumen(lado, numeroLados, apotema, altura);
        // Assert
        Assert.Equal(expected, actual, 3);
    }
}
