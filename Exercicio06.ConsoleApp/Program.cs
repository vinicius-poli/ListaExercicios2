namespace Exercicio06.ConsoleApp;

public class TemperaturaCelsius

{
    public int graus;
    public double ObtemTemperaturaEmFahrenheit()
    {
        double grausFahrenheit = (((9 * graus) + 160) / 5);
        return grausFahrenheit;
    }
}

class TesteTemperaturaCelsius
{
    static void Main(string[] args)
    {
        TemperaturaCelsius temperatura = new TemperaturaCelsius();
        temperatura.graus = 30;
        Console.WriteLine($"O resultado da conversão é: {temperatura.ObtemTemperaturaEmFahrenheit()}");

}
}
