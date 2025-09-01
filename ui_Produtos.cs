using System;
using System.Globalization;

public class UIProdutos
{
    private readonly Estoque estoque;

    public UIProdutos(Estoque estoque)
    {
        this.estoque = estoque;
    }

    public void Executar()
    {
        while (true)
        {
            MostrarMenu();
            Console.Write("Escolha uma opção: ");
            var entrada = Console.ReadLine();

            if (!int.TryParse(entrada, out int opcao))
            {
                Console.WriteLine("Opção inválida. Tente novamente.");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    CadastrarProduto();
                    break;
                case 2:
                    estoque.ListarProdutos();
                    break;
                case 3:
                    estoque.RelatorioEstoque();
                    break;
                case 4:
                    Console.WriteLine("Saindo...");
                    return;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    return;
            }
        }
    }

    private void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== GESTÃO DE PRODUTOS ===");
        Console.WriteLine("1. Adicionar Produto");
        Console.WriteLine("2. Listar Produtos");
        Console.WriteLine("3. Relatório de Estoque");
        Console.WriteLine("4. Sair");
        Console.WriteLine();
    }

    private void CadastrarProduto()
    {
        Console.Write("Nome: ");
        string nome = (Console.ReadLine() ?? "").Trim();

        int codigo = LerInt("Código (inteiro): ");
        int quantidade = LerInt("Quantidade (inteiro): ");
        double preco = LerDouble("Preço (ex: 12,50 ou 12.50): ");

        var produto = new Produto(nome, quantidade, codigo, preco);
        estoque.AdicionarProduto(produto);
        Console.WriteLine("Produto cadastrado com sucesso!");
    }

    private int LerInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            if (int.TryParse(s, out int v) && v >= 0) return v;
            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }

    private double LerDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();

            if (double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out double v) ||
                double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out v))
            {
                if (v >= 0) return v;
            }
            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }
}
