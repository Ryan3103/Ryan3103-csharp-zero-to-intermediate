Carrinho carrinho = new Carrinho();

Produto produto1 = new Produto("Teclado", 150);
Produto produto2 = new Produto("Mouse", 80);
Produto produto3 = new Produto("Monitor", 900);

ItemCarrinho item1 = new ItemCarrinho(produto1, 2);
ItemCarrinho item2 = new ItemCarrinho(produto2, 1);
ItemCarrinho item3 = new ItemCarrinho(produto3, 1);

carrinho.AdicionarItem(item1);
carrinho.AdicionarItem(item2);
carrinho.AdicionarItem(item3);

Console.WriteLine("=============== CARRINHO ================");

carrinho.ExibirItens();

Console.WriteLine("-----------------------------------------");
Console.WriteLine($"Total: R$ {carrinho.CalcularTotal():F2}");