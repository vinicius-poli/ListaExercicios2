using System;

namespace Exercicios.Exercicio4
{
    public class Percurso
    {
        public int kilometragemInicial;
        public int kilometragemFinal;
        public int consumo;
        public double CalcularGasto()
        {
            double distanciaPercorrida = kilometragemFinal - kilometragemInicial;
            double gastoTotal = distanciaPercorrida / consumo;
            return gastoTotal;
            }
    }

    class TestePercurso
    {
        static void Main(string[] args)
        {
            Percurso viagemPraCasa = new Percurso();
            viagemPraCasa.kilometragemInicial = 10;
            viagemPraCasa. kilometragemFinal = 25;
            viagemPraCasa.consumo = 10;

            Console.WriteLine($"O consumo de combustível po Km é: {viagemPraCasa.CalcularGasto()}");
        }
    }
}

    




