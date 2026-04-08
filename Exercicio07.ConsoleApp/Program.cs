namespace Exercicio07.ConsoleApp;

public class Vendedor
{
    public int salarioFixo;
    public int totalVendas;
    public int percentualGanho;
    public double CalcularSalario()
    {
        double comissao = totalVendas * (percentualGanho / 100);
        double salarioTotal = (salarioFixo + comissao);
        
        return salarioTotal;
    }

}
class Program
{
    static void Main(string[] args)
    {
        Vendedor funcionario = new Vendedor();
        funcionario.salarioFixo = 2000;
        funcionario.totalVendas = 20000;
        funcionario.percentualGanho = 30;

        Console.WriteLine($"O salário total do vendedor é: R$ {funcionario.CalcularSalario():F2}");
    }
}
