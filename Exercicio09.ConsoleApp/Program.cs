namespace Exercicio09.ConsoleApp;

public class Aluno
{
    public double nota1;
    public double nota2;
    public double nota3;
    public double nota4;
    public double ObtemMediaHarmonica()
    {
        double mediaHarmonica = (4 / ((1 / nota1) + (1 / nota2) + (1 / nota3) + (1 / nota4)));
        return mediaHarmonica;
    }

}
class Program
{
    static void Main(string[] args)
    {
        Aluno aluno = new Aluno();
        
        aluno.nota1 = 5;
        aluno.nota2 = 9;
        aluno.nota3 = 6;
        aluno.nota4 = 7;

        Console.WriteLine($"A média harmônca do aluno é: {aluno.ObtemMediaHarmonica():F2}");
    }
}
