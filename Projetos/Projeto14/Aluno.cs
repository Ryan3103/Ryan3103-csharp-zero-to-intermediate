class Aluno
{
    public string Nome {get; private set;}
    public int Idade {get; private set;}
    public string Curso {get; private set;}

    public Aluno (string nome, int idade, string curso)
    {
        Nome = nome;
        Idade = idade;
        Curso = curso;
    }

    public void ExibirDados()
    {
        Console.WriteLine($"Nome: {Nome}");
        Console.WriteLine($"Idade: {Idade}");
        Console.WriteLine($"Curso: {Curso}");
    }
}