using System;
using System.Reflection.Metadata.Ecma335;

namespace Exercicio03.ConsoleApp;

public class Cilindro
{
    public int altura;
    public int raio;
    public double ObtemVolume()
    {
        double areab = (Math.PI * raio * raio);
        double volume = (areab * altura);

        return volume;
    }
}
class TesteCilindro
{
    static void Main(string[] args)
    {
        Cilindro cilindro = new Cilindro();
        cilindro.raio = 10;
        cilindro.altura = 30;

        Console.WriteLine($"O volume do cilindro é: {cilindro.ObtemVolume():F2}");
    }
}
