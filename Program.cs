using System;
using System.Collections.Generic;
class Program
{
    static void Main(string[] args)
    {

        var estoque = new Estoque();
        var ui = new UIProdutos(estoque);
        ui.Executar();

    }
}