namespace Execicio10.ConsoleApp;

class Aluno
{
    public int nota1;
    public int nota2;

    public double ObtemMediaPonderada()
    {
        int pesoNota1 = 4;
        int pesoNota2 = 6;

        double mediaPonderada = ((nota1 * pesoNota1) + (nota2 * pesoNota2)) / (pesoNota1 + pesoNota2);

        return mediaPonderada;    
    }
}

class Program
{
    static void Main(string[] args)
    {
        Aluno aluno = new Aluno();
        aluno.nota1 = 6;
        aluno.nota2 = 9;

        Console.WriteLine($"A média ponderada do aluno é: {aluno.ObtemMediaPonderada():F2}");
    }
}

