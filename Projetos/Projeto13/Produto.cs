class Produto
{
    public string Nome { get; private set; }
    public double Preco { get; private set; }

    public Produto(string nome, double preco)
    {
        Nome = nome;

        if (preco <= 0)
        {
            throw new ArgumentException("Preço inválido.");
        }
        Preco = preco;
    }
}