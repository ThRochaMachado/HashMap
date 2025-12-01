using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, string> etiquetas = new Dictionary<string, string>();
        int opcao;

        do
        {
            Console.WriteLine("\n==== Sistema de Rastreamento de Encomendas ====");
            Console.WriteLine("1 - Adicionar etiqueta");
            Console.WriteLine("2 - Pesquisar por código de rastreio");
            Console.WriteLine("3 - Pesquisar por código de barras");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Entrada inválida! Tente novamente.");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    AdicionarEtiqueta(etiquetas);
                    break;

                case 2:
                    PesquisarPorRastreio(etiquetas);
                    break;

                case 3:
                    PesquisarPorCodigoBarras(etiquetas);
                    break;

                case 0:
                    Console.WriteLine("Encerrando o sistema...");
                    break;

                default:
                    Console.WriteLine("Opção inválida! Tente novamente.");
                    break;
            }

        } while (opcao != 0);
    }

    static void AdicionarEtiqueta(Dictionary<string, string> etiquetas)
    {
        Console.Write("\nDigite o código de rastreio: ");
        string rastreio = Console.ReadLine();

        if (etiquetas.ContainsKey(rastreio))
        {
            Console.WriteLine("⚠ Esse código de rastreio já está cadastrado!");
            return;
        }

        Console.Write("Digite o código de barras da encomenda: ");
        string codigoBarras = Console.ReadLine();

        if (etiquetas.ContainsValue(codigoBarras))
        {
            Console.WriteLine("⚠ Esse código de barras já está vinculado a outra encomenda!");
            return;
        }

        etiquetas.Add(rastreio, codigoBarras);
        Console.WriteLine("✔ Etiqueta cadastrada com sucesso!");
    }

    static void PesquisarPorRastreio(Dictionary<string, string> etiquetas)
    {
        Console.Write("\nDigite o código de rastreio a pesquisar: ");
        string rastreio = Console.ReadLine();

        if (etiquetas.TryGetValue(rastreio, out string codigoBarras))
        {
            Console.WriteLine($"✔ Encomenda encontrada!\nRastreio: {rastreio}\nCódigo de Barras: {codigoBarras}");
        }
        else
        {
            Console.WriteLine("❌ Nenhuma encomenda encontrada para esse rastreio.");
        }
    }

    static void PesquisarPorCodigoBarras(Dictionary<string, string> etiquetas)
    {
        Console.Write("\nDigite o código de barras da encomenda: ");
        string codigoBarras = Console.ReadLine();

        var resultado = etiquetas.FirstOrDefault(x => x.Value == codigoBarras);

        if (!resultado.Equals(default(KeyValuePair<string, string>)))
        {
            Console.WriteLine($"✔ Encomenda encontrada!\nRastreio: {resultado.Key}\nCódigo de Barras: {resultado.Value}");
        }
        else
        {
            Console.WriteLine("❌ Nenhuma encomenda encontrada com esse código de barras.");
        }
    }
}
