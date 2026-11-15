class ItemCarrinho
{
    public Produto Produto { get; private set; }
    public int Quantidade { get; private set; }

    public ItemCarrinho(Produto produto, int quantidade)
    {
        Produto = produto;
        if (quantidade <= 0)
        {
            throw new ArgumentException("Quantidade inválida.");
        }
        Quantidade = quantidade;
    }

    public double CalcularSubtotal()
    {
        return Produto.Preco * Quantidade;
    }
}