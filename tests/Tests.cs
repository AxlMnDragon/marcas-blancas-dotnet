using Xunit;

public class Tests
{
    [Fact]
    public void Test_Suma()
    {
        int a = 2;
        int b = 3;
        int resultado = a + b;
        Assert.Equal(5, resultado);
    }

    [Fact]
    public void Test_PrecioMarcaBlancaMenorQueMarcaNormal()
    {
        // Una marca blanca es hasta 45% más económica
        double precioMarcaNormal = 100.0;
        double descuento = 0.45;
        double precioMarcaBlanca = precioMarcaNormal * (1 - descuento);
        Assert.True(precioMarcaBlanca < precioMarcaNormal);
        Assert.Equal(55.0, precioMarcaBlanca);
    }

    [Fact]
    public void Test_CuotaMercadoEspaña()
    {
        // Cuota actual de marcas blancas en España
        int cuotaActual = 22;
        int cuotaProyectada = 45;
        Assert.True(cuotaProyectada > cuotaActual);
    }

    [Fact]
    public void Test_TiposMarcasBlancas()
    {
        string[] tipos = { "Tradicional", "Segunda Generacion", "Privada" };
        Assert.Equal(3, tipos.Length);
    }
}
