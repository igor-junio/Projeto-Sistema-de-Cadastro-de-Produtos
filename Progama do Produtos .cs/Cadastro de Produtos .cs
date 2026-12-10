//1. Dados do produto
//Cada produto deverá possuir:
//Código;
//Nome;
//Preço;
//Quantidade em estoque.

//2. Funcionalidades obrigatórias
//O sistema deverá apresentar um menu com as seguintes opções:
//Cadastrar produto: permitir inserir um novo produto.
//Listar produtos: exibir todos os produtos cadastrados.
//Atualizar produto: permitir modificar os dados de um produto existente.
//Excluir produto: remover um produto pelo seu código.
//Sair: encerrar o programa.
//Os produtos deverão ser armazenados em uma lista (List<Produto>). Não é necessário utilizar banco de dados.


using System;
using System.Collections.Generic;

class Produto
{
    public int Codigo { get; set; }
    public string Nome { get; set; }
    public double Preco { get; set; }
    public int Quantidade { get; set; }

    public Produto(int codigo, string nome, double preco, int quantidade)
    {
        Codigo = codigo;
        Nome = nome;
        Preco = preco;
        Quantidade = quantidade;
    }
}

class Program
{
    static List<Produto> produtos = new List<Produto>();

    static void Main(string[] args)
    {
        int opcao;

        do
        {
            Console.WriteLine("\n===== SISTEMA DE CADASTRO DE PRODUTOS =====");
            Console.WriteLine("1 - Cadastrar produto");
            Console.WriteLine("2 - Listar produtos");
            Console.WriteLine("3 - Atualizar produto");
            Console.WriteLine("4 - Excluir produto");
            Console.WriteLine("5 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida!");
                opcao = 0;
                continue;
            }
            switch (opcao)
            {
                case 1:
                    CadastrarProduto();
                    break;

                case 2:
                    ListarProdutos();
                    break;

                case 3:
                    AtualizarProduto();
                    break;

                case 4:
                    ExcluirProduto();
                    break;

                case 5:
                    Console.WriteLine("Programa encerrado!");
                    break;

                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

        } while (opcao != 5);
    }

    static void CadastrarProduto()
    {
        Console.Write("\nDigite o código: ");
        int codigo = int.Parse(Console.ReadLine());

        if (produtos.Exists(p => p.Codigo == codigo))
        {
            Console.WriteLine("Já existe um produto com esse código!");
            return;
        }
            Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();

        Console.Write("Digite o preço: ");
        double preco = double.Parse(Console.ReadLine());

        Console.Write("Digite a quantidade: ");
        int quantidade = int.Parse(Console.ReadLine());

        Produto produto = new Produto(codigo, nome, preco, quantidade);

        produtos.Add(produto);

        Console.WriteLine("Produto cadastrado com sucesso!");
    }
      static void ListarProdutos()
    {
          Console.WriteLine("\n===== PRODUTOS CADASTRADOS =====");

        if (produtos.Count == 0)
        {
            Console.WriteLine("Nenhum produto cadastrado.");
            return;
        }

        foreach (Produto produto in produtos)
        {
            Console.WriteLine("-----------------------------");
            Console.WriteLine("Código: " + produto.Codigo);
            Console.WriteLine("Nome: " + produto.Nome);
            Console.WriteLine("Preço: R$ " + produto.Preco.ToString("F2"));
            Console.WriteLine("Quantidade: " + produto.Quantidade);
        }
    }

    static void AtualizarProduto()
    {
        Console.Write("\nDigite o código do produto: ");
        int codigo = int.Parse(Console.ReadLine());

        Produto produto = produtos.Find(p => p.Codigo == codigo);

        if (produto == null)
        {
            Console.WriteLine("Produto não encontrado!");
            return;
        }
     Console.Write("Novo nome: ");
        produto.Nome = Console.ReadLine();

        Console.Write("Novo preço: ");
        produto.Preco = double.Parse(Console.ReadLine());

        Console.Write("Nova quantidade: ");
        produto.Quantidade = int.Parse(Console.ReadLine());

        Console.WriteLine("Produto atualizado com sucesso!");
    }
    static void ExcluirProduto()
    {
        Console.Write("\nDigite o código do produto: ");
        int codigo = int.Parse(Console.ReadLine());

        Produto produto = produtos.Find(p => p.Codigo == codigo);

        if (produto == null)
        {
            Console.WriteLine("Produto não encontrado!");
            return;
        }

        produtos.Remove(produto);

        Console.WriteLine("Produto excluído com sucesso!");
    }
}
