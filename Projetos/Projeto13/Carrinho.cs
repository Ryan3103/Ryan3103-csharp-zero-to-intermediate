class Carrinho
{
    private List<ItemCarrinho> itens = new List<ItemCarrinho>();

    public void AdicionarItem(ItemCarrinho item)
    {
        itens.Add(item);
    }

    public void ExibirItens()
    {
        foreach (ItemCarrinho item in itens)
        {
            Console.WriteLine($"{item.Produto.Nome} - R$ {item.Produto.Preco:F2} - Quantidade: {item.Quantidade} - Subtotal: {item.CalcularSubtotal():F2}");
        }
    }

    public double CalcularTotal()
    {
        double soma = 0;
        foreach (ItemCarrinho item in itens)
        {
            soma += item.CalcularSubtotal();
        }
        return soma;
    }
}