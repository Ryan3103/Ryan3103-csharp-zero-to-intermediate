class Pedido
{
    public int Numero {get; private set;}

    public Pedido(int numero)
    {
        if (numero <= 0)
        {
            throw new ArgumentException("Número do pedido inválido.");
        }

        Numero = numero;
    }

    private List<Produto> produtos = new List<Produto>();

    public void AdicionarProduto(Produto produto)
    {
        produtos.Add(produto);
    }
    public void ExibirProdutos()
    {
        foreach (Produto produto in produtos)
        {
            Console.WriteLine($"{produto.Nome} - {produto.Preco}");
        }
    }
    public double CalcularTotal()
    {
        double total = 0;
        foreach (Produto produto in produtos)
        {
            total += produto.Preco;
        }
        return total;
    }
}