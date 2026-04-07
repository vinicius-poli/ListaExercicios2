namespace Exercicio02.ConsoleApp;

public class TemperaturaFahrenheit
{
    public int graus;
    public double ObtemTemperaturaEmCelsius()
    {
        double grausCelsius = (graus - 32) * 5 / 9;

        return grausCelsius;
    }

}
class TesteTemperaturaFahrenheit

{
    static void Main(string[] args)
    {
    TemperaturaFahrenheit temperatura = new TemperaturaFahrenheit();

    temperatura.graus = 30;

    Console.WriteLine("O resultado da conversão é: {0}", temperatura.ObtemTemperaturaEmCelsius());
    }
}