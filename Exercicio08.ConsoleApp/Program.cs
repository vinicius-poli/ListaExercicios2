namespace Exercicio08.ConsoleApp;

public class LataOleo
{
    public int raio;
    public int altura;
    public double ObtemVolume()
    {
        double volume = ((Math.PI * raio * raio * altura));
        return volume;
    }
}
class Program
{
    static void Main(string[] args)
    {
        LataOleo lata = new LataOleo();
        
        lata.raio = 3;
        lata.altura = 5;
        
        Console.WriteLine($"O volume de uma lata de óleo é: {lata.ObtemVolume():F2}");
    }
}
