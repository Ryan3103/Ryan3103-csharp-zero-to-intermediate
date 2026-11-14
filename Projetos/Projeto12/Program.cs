Pedido pedido = new Pedido(101);

Produto produto1 = new Produto("Teclado", 150);
Produto produto2 = new Produto("Mouse", 80);
Produto produto3 = new Produto("Monitor", 900);

pedido.AdicionarProduto(produto1);
pedido.AdicionarProduto(produto2);
pedido.AdicionarProduto(produto3);

Console.WriteLine($"=== Pedido {pedido.Numero} ===");

pedido.ExibirProdutos();

Console.WriteLine($"Total: R$ {pedido.CalcularTotal():F2}");