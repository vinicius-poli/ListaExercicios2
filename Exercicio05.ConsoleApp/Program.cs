using System;

namespace Exercicio05.ConsoleApp;

public class Esfera
{
    public int raio;
    public double ObtemVolume()
    {
        double volume = ((4 * Math.PI * Math.Pow(raio, 3) / 3));
        return volume;
    }
}
class TesteEsfera
{
    static void Main(string[] args)
    {
        Esfera esfera = new Esfera();
        esfera.raio = 10;
        
        Console.Write($"O volume da esfera é: {esfera.ObtemVolume():F2}");
    }
}

