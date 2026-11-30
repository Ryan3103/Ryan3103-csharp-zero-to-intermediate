class Program
{
    static void Main()
    {
        Console.WriteLine("Digite um nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite a sua 1º nota: ");
        double nota1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a sua 2º nota: ");
        double nota2 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite a sua 3º nota: ");
        double nota3 = double.Parse(Console.ReadLine());

        double soma = nota1 + nota2 + nota3;

        double media = soma / 3;

        string situacao;
        if (media >= 7)
        {
            situacao = "Aprovado!";
        }
        else if (media >= 5)
        {
            situacao = "Recuperação!";
        }
        else
        {
            situacao = "Reprovado!";
        }

        Console.WriteLine($"Aluno: {nome}");
        Console.WriteLine($"Média: {media:F2}");
        Console.WriteLine($"Situação: {situacao}");
    }
}