using ProjItensLoja;

// 1. Criamos o pedido do João
Pedido p = new Pedido
{
    Id = 1,
    Cliente = "João"
};

// 2. Preenchemos previamente com 3 itens
p.AdicionarItem(new ItemPedido { Descricao = "Teclado Mecânico", Quantidade = 1, PrecoUnitario = 250.00m });
p.AdicionarItem(new ItemPedido { Descricao = "Mouse Gamer", Quantidade = 2, PrecoUnitario = 120.50m });
p.AdicionarItem(new ItemPedido { Descricao = "Mousepad Extra Grande", Quantidade = 1, PrecoUnitario = 80.00m });

int escolha = 10;

while (escolha != 0)
{
    Console.Clear();
    Console.WriteLine($"=== LOJA VIRTUAL - CLIENTE: {p.Cliente} ===\n");
    Console.WriteLine("1 - Adicionar novo item ao carrinho");
    Console.WriteLine("2 - Exibir pedido");
    Console.WriteLine("0 - Sair\n");
    Console.Write("Informe o número da opção desejada: ");

    try
    {
        escolha = int.Parse(Console.ReadLine());

        switch (escolha)
        {
            case 1:
                // Instanciamos um novo item para leitura do console
                ItemPedido novoItem = new ItemPedido();

                Console.Write("\nDigite a descrição do produto: ");
                novoItem.Descricao = Console.ReadLine();

                Console.Write("Digite o valor unitário: ");
                novoItem.PrecoUnitario = decimal.Parse(Console.ReadLine());

                Console.Write("Digite a quantidade: ");
                novoItem.Quantidade = int.Parse(Console.ReadLine());

                if (p.AdicionarItem(novoItem))
                {
                    Console.WriteLine("\nProduto adicionado com sucesso!");
                }
                else
                {
                    Console.WriteLine("\nFalha ao adicionar produto. Verifique os valores digitados.");
                }

                Console.WriteLine("Pressione Enter para continuar...");
                Console.ReadLine();
                break;

            case 2:
                Console.Clear();
                p.Exibir();
                break;

            case 0:
                Console.WriteLine("Saindo do programa...");
                break;

            default:
                Console.WriteLine("\nOpção inválida! Pressione Enter para tentar novamente.");
                Console.ReadLine();
                break;
        }
    }
    catch
    {
        Console.WriteLine("\nInforme um valor válido (apenas números). Pressione Enter para continuar.");
        Console.ReadLine();
    }
}