using System;
using System.Dynamic;

public class Produto
{
    public string Nome { get; set; }
    public int Quantidade { get; set; }
    public int Codigo { get; set; }
    public double Preco { get; set; }

    public Produto(string nome, int quantidade, int codigo, double preco)
    {
        Nome = nome;
        Quantidade = quantidade;
        Codigo = codigo;
        Preco = preco;
    
    }
    public double CalcularValorTotal_ParaCadaProduto()
    {
        return Quantidade * Preco;
    }
    
}