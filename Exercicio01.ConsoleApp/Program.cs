using System;

namespace Exercicio01.ConsoleApp;


        public class CaixaRetangular
        {
            public int altura;
            public int comprimento;
            public int largura;

            public double ObterVolume()
            {
            double volume = altura * comprimento * largura;

            return volume;
            }

        }

        class TesteCaixaRetangular
    {
        static void Main(string[] args)
        {
            CaixaRetangular caixa = new CaixaRetangular();
            caixa.altura = 10;
            caixa.comprimento = 10;
            caixa.largura = 10;

            Console.WriteLine("O volume da caixa é {0}", caixa.ObterVolume());
        }
    }



