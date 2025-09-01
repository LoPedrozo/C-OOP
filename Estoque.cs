using System;
using System.Collections.Generic;

public class Estoque
{
    private readonly List<Produto> produtos = new List<Produto>();

    public void AdicionarProduto(Produto produto)
    {
        produtos.Add(produto);
    }

    public double CalcularValorTotal_Estoque()
    {
        double total = 0;
        foreach (var p in produtos)
            total += p.CalcularValorTotal_ParaCadaProduto();
        return total;
    }

    public void ListarProdutos()
    {
        if (produtos.Count == 0)
        {
            Console.WriteLine("Não há produtos cadastrados.");
            return;
        }

        Console.WriteLine("--- LISTA DE PRODUTOS ---");
        Console.WriteLine($"{"Código",-8} {"Nome",-20} {"Preço",10} {"Qtd",6} {"Total",12}");

        foreach (var produto in produtos)
        {
            double totalProduto = produto.CalcularValorTotal_ParaCadaProduto();
            Console.WriteLine(
                $"{produto.Codigo,-8} {produto.Nome,-20} {produto.Preco,10:F2} {produto.Quantidade,6} {totalProduto,12:F2}"
            );
        }
        Console.WriteLine();
    }

    public void RelatorioEstoque()
    {
        if (produtos.Count == 0)
        {
            Console.WriteLine("O estoque está vazio.");
            return;
        }

        Console.WriteLine("=== RELATÓRIO DE ESTOQUE ===");
        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"{"Código",-8} {"Nome",-20} {"Preço",10} {"Qtd",6} {"Total",12}");
        Console.WriteLine(new string('-', 70));

        double totalGeral = 0;

        foreach (var produto in produtos)
        {
            double totalProduto = produto.CalcularValorTotal_ParaCadaProduto();
            totalGeral += totalProduto;

            Console.WriteLine(
                $"{produto.Codigo,-8} {produto.Nome,-20} {produto.Preco,10:F2} {produto.Quantidade,6} {totalProduto,12:F2}"
            );
        }

        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"{ "TOTAL GERAL",-46} {totalGeral,12:F2}");
        Console.WriteLine();
    }
}
