using System;
using System.Collections.Generic;

// 1. Classe Cliente
public class Cliente
{
    public string Nome { get; set; }
    public string Endereco { get; set; }

    public Cliente(string nome, string endereco)
    {
        Nome = nome;
        Endereco = endereco;
    }
}

// 2. Classe Produto
public abstract class Produto
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }

    protected Produto(string nome, decimal preco)
    {
        Nome = nome;
        Preco = preco;
    }

    public abstract void ExibirDetalhes();
}

// 3. Classe Lanche
public class Lanche : Produto
{
    public List<string> Ingredientes { get; set; }

    public Lanche(string nome, decimal preco, List<string> ingredientesPadrao) : base(nome, preco)
    {
        Ingredientes = new List<string>(ingredientesPadrao);
    }

    public void RemoverIngrediente(int indice)
    {
        if (indice >= 0 && indice < Ingredientes.Count)
        {
            Console.WriteLine($"[-] Removido: {Ingredientes[indice]}");
            Ingredientes.RemoveAt(indice);
        }
    }

    public void AdicionarExtra(string ingredienteExtra, decimal valorAdicional)
    {
        Ingredientes.Add(ingredienteExtra + " (Extra)");
        Preco += valorAdicional;
        Console.WriteLine($"[+] Adicionado: {ingredienteExtra} (+ R$ {valorAdicional:F2})");
    }

    public override void ExibirDetalhes()
    {
        string todosIngredientes = string.Join(", ", Ingredientes);
        Console.WriteLine($"- Lanche: {Nome} | Ingredientes: {todosIngredientes} | R$ {Preco:F2}");
    }
}

// 4. Classe Bebida
public class Bebida : Produto
{
    public string Tamanho { get; set; }

    public Bebida(string nome, decimal preco, string tamanho) : base(nome, preco)
    {
        Tamanho = tamanho;
    }

    public override void ExibirDetalhes()
    {
        Console.WriteLine($"- Bebida: {Nome} | Tamanho: {Tamanho} | R$ {Preco:F2}");
    }
}

// 5. Classe Pedido
public class Pedido
{
    public Cliente Cliente { get; set; }
    public List<Produto> Produtos { get; set; }
    public decimal Total { get; set; }

    public Pedido(Cliente cliente)
    {
        Cliente = cliente;
        Produtos = new List<Produto>();
        Total = 0;
    }

    public void AdicionarProduto(Produto produto)
    {
        Produtos.Add(produto);
        Total += produto.Preco;
    }

    public void ExibirResumo()
    {
        Console.WriteLine($"\n===================================");
        Console.WriteLine($"       RESUMO DO PEDIDO");
        Console.WriteLine($"===================================");
        Console.WriteLine($"Cliente: {Cliente.Nome}");
        Console.WriteLine($"Endereço: {Cliente.Endereco}");
        Console.WriteLine($"\nItens comprados:");

        foreach (var produto in Produtos)
        {
            produto.ExibirDetalhes();
        }

        Console.WriteLine($"\nSubtotal: R$ {Total:F2}");

        decimal taxaEntrega = 5.00m;

        if (Total > 50.00m)
        {
            decimal desconto = Total * 0.10m;
            Total -= desconto;
            Console.WriteLine($"Desconto (10%): - R$ {desconto:F2} (Parabéns, seu pedido passou de R$ 50!)");
        }

        Total += taxaEntrega;
        Console.WriteLine($"Taxa de Entrega: R$ {taxaEntrega:F2}");
        Console.WriteLine($"-----------------------------------");
        Console.WriteLine($"TOTAL A PAGAR: R$ {Total:F2}");
        Console.WriteLine($"===================================\n");
    }
}

// 6.Classe principal
public class Program
{
    public static void Main()
    {
        // Nome da lanchonete
        Console.WriteLine("=== BEM-VINDO À MATHS LANCHES ===");

        Console.Write("Por favor, digite o seu nome: ");
        string nomeCliente = Console.ReadLine();

        Console.Write("Digite o endereço para entrega: ");
        string enderecoCliente = Console.ReadLine();

        Cliente cliente = new Cliente(nomeCliente, enderecoCliente);
        Pedido pedido = new Pedido(cliente);

        bool comprando = true;

        while (comprando)
        {
            Console.WriteLine("\n--- CARDÁPIO PRINCIPAL ---");
            Console.WriteLine("1 - Lanches");
            Console.WriteLine("2 - Bebidas");
            Console.WriteLine("0 - Finalizar e Pagar");
            Console.Write("Escolha uma categoria: ");

            string opcao = Console.ReadLine();

            if (opcao == "1")
            {
                // cardapio dos lanches
                Console.WriteLine("\n--- OPÇÕES DE LANCHES ---");
                Console.WriteLine("1 - Hambúrguer Tradicional (R$ 25,00)");
                Console.WriteLine("2 - X-Burguer (R$ 28,00)");
                Console.WriteLine("3 - X-Bacon (R$ 32,00)");
                Console.WriteLine("4 - X-Egg (R$ 30,00)");
                Console.WriteLine("5 - X-Maths (R$ 38,00)");
                Console.WriteLine("6 - X-Tudão (R$ 45,00)");
                Console.WriteLine("0 - Voltar");
                Console.Write("Escolha um lanche: ");

                string lancheEscolhido = Console.ReadLine();

                string nomeDoLanche = "";
                decimal precoDoLanche = 0;
                List<string> ingredientesBase = new List<string>();

                switch (lancheEscolhido)
                {
                    case "1":
                        nomeDoLanche = "Hambúrguer Tradicional";
                        precoDoLanche = 25.00m;
                        ingredientesBase = new List<string> { "Pão", "Carne", "Queijo", "Salada" };
                        break;
                    case "2":
                        nomeDoLanche = "X-Burguer";
                        precoDoLanche = 28.00m;
                        ingredientesBase = new List<string> { "Pão", "Queijo", "Salada", "Hambúrguer", "Presunto", "Batata Palha", "Milho" };
                        break;
                    case "3":
                        nomeDoLanche = "X-Bacon";
                        precoDoLanche = 32.00m;
                        ingredientesBase = new List<string> { "Pão", "Queijo", "Salada", "Hambúrguer", "Bacon", "Batata Palha" };
                        break;
                    case "4":
                        nomeDoLanche = "X-Egg";
                        precoDoLanche = 30.00m;
                        ingredientesBase = new List<string> { "Pão", "Queijo", "Salada", "Hambúrguer", "Ovo", "Batata Palha" };
                        break;
                    case "5":
                        nomeDoLanche = "X-Maths";
                        precoDoLanche = 38.00m;
                        ingredientesBase = new List<string> { "Pão", "2 Hambúrgueres", "Salada", "Frango Empanado", "Queijo", "Batata Palha" };
                        break;
                    case "6":
                        nomeDoLanche = "X-Tudão";
                        precoDoLanche = 45.00m;
                        ingredientesBase = new List<string> { "Pão", "Queijo", "Salada", "2 Hambúrgueres", "Ovo", "Bacon", "Frango Empanado", "Batata Palha", "Presunto", "Milho" };
                        break;
                    case "0":
                        break;
                    default:
                        Console.WriteLine("Lanche inválido!");
                        break;
                }

                if (nomeDoLanche != "")
                {
                    Lanche lancheAtual = new Lanche(nomeDoLanche, precoDoLanche, ingredientesBase);
                    bool personalizando = true;

                    while (personalizando)
                    {
                        Console.WriteLine($"\nPersonalizando: {lancheAtual.Nome} (Valor Atual: R$ {lancheAtual.Preco:F2})");
                        Console.WriteLine("Ingredientes atuais:");

                        for (int i = 0; i < lancheAtual.Ingredientes.Count; i++)
                        {
                            Console.WriteLine($"[{i}] - {lancheAtual.Ingredientes[i]}");
                        }

                        Console.WriteLine("\nO que deseja fazer?");
                        Console.WriteLine("1 - Adicionar Extra (+ R$ 2,00)");
                        Console.WriteLine("2 - Remover um ingrediente");
                        Console.WriteLine("0 - Concluir este lanche");
                        Console.Write("Escolha: ");

                        string acaoPersonalizacao = Console.ReadLine();

                        if (acaoPersonalizacao == "1")
                        {
                            Console.WriteLine("\nExtras disponíveis:");
                            Console.WriteLine("1 - Picles | 2 - Tomate | 3 - Pepino | 4 - Queijo | 5 - Salada | 6 - Cebola");
                            Console.Write("Digite o número do extra: ");
                            string numExtra = Console.ReadLine();

                            if (numExtra == "1") lancheAtual.AdicionarExtra("Picles", 2.00m);
                            else if (numExtra == "2") lancheAtual.AdicionarExtra("Tomate", 2.00m);
                            else if (numExtra == "3") lancheAtual.AdicionarExtra("Pepino", 2.00m);
                            else if (numExtra == "4") lancheAtual.AdicionarExtra("Queijo", 2.00m);
                            else if (numExtra == "5") lancheAtual.AdicionarExtra("Salada", 2.00m);
                            else if (numExtra == "6") lancheAtual.AdicionarExtra("Cebola", 2.00m);
                            else Console.WriteLine("Opção de extra inválida.");
                        }
                        else if (acaoPersonalizacao == "2")
                        {
                            Console.Write("Digite o NÚMERO (entre colchetes [ ]) do ingrediente para remover: ");
                            if (int.TryParse(Console.ReadLine(), out int indiceRemover))
                            {
                                lancheAtual.RemoverIngrediente(indiceRemover);
                            }
                        }
                        else if (acaoPersonalizacao == "0")
                        {
                            personalizando = false;
                            pedido.AdicionarProduto(lancheAtual);
                            Console.WriteLine($" {lancheAtual.Nome} adicionado ao carrinho!");
                        }
                    }
                }
            }
            else if (opcao == "2")
            {
                // Cardapio das bebidas
                Console.WriteLine("\n--- OPÇÕES DE BEBIDAS ---");
                Console.WriteLine("1 - Coca-Cola (R$ 6,00)");
                Console.WriteLine("2 - Fanta (R$ 5,00)");
                Console.WriteLine("3 - Guaraná (R$ 5,00)");
                Console.WriteLine("4 - Sprite (R$ 5,00)");
                Console.WriteLine("5 - Água (R$ 3,00)");
                Console.WriteLine("6 - Heineken (R$ 8,00)");
                Console.WriteLine("7 - Skol (R$ 5,50)");
                Console.WriteLine("8 - Budweiser (R$ 7,00)");
                Console.WriteLine("0 - Voltar");
                Console.Write("Escolha uma bebida: ");

                string bebidaEscolhida = Console.ReadLine();

                string nomeDaBebida = "";
                decimal precoDaBebida = 0;
                string tamanhoBebida = "";

                switch (bebidaEscolhida)
                {
                    case "1":
                        nomeDaBebida = "Coca-Cola"; precoDaBebida = 6.00m; tamanhoBebida = "350ml"; break;
                    case "2":
                        nomeDaBebida = "Fanta"; precoDaBebida = 5.00m; tamanhoBebida = "350ml"; break;
                    case "3":
                        nomeDaBebida = "Guaraná"; precoDaBebida = 5.00m; tamanhoBebida = "350ml"; break;
                    case "4":
                        nomeDaBebida = "Sprite"; precoDaBebida = 5.00m; tamanhoBebida = "350ml"; break;
                    case "5":
                        nomeDaBebida = "Água"; precoDaBebida = 3.00m; tamanhoBebida = "500ml"; break;
                    case "6":
                        nomeDaBebida = "Heineken"; precoDaBebida = 8.00m; tamanhoBebida = "330ml"; break;
                    case "7":
                        nomeDaBebida = "Skol"; precoDaBebida = 5.50m; tamanhoBebida = "350ml"; break;
                    case "8":
                        nomeDaBebida = "Budweiser"; precoDaBebida = 7.00m; tamanhoBebida = "330ml"; break;
                    case "0":
                        break;
                    default:
                        Console.WriteLine(" Bebida inválida!");
                        break;
                }

                if (nomeDaBebida != "")
                {
                    Bebida bebida = new Bebida(nomeDaBebida, precoDaBebida, tamanhoBebida);
                    pedido.AdicionarProduto(bebida);
                    Console.WriteLine($" {bebida.Nome} adicionada ao carrinho!");
                }
            }
            else if (opcao == "0")
            {
                comprando = false;
            }
            else
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
            }
        }

        Console.Clear();
        pedido.ExibirResumo();
    }
}
