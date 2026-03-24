using System;
using System.Collections.Generic;
using System.Linq;

class Programa
{
    static Dictionary<string, (string grupo, double carga, int reps)> exercicios 
        = new Dictionary<string, (string, double, int)>();

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Adicionar exercício");
            Console.WriteLine("2 - Listar exercícios");
            Console.WriteLine("3 - Buscar exercício por nome");
            Console.WriteLine("4 - Filtrar por grupo muscular");
            Console.WriteLine("5 - Calcular carga total");
            Console.WriteLine("6 - Exercício mais pesado");
            Console.WriteLine("7 - Remover exercício");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: Adicionar(); break;
                case 2: Listar(); break;
                case 3: Buscar(); break;
                case 4: Filtrar(); break;
                case 5: CalcularCargaTotal(); break;
                case 6: MaisPesado(); break;
                case 7: Remover(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Opção inválida!"); break;
            }

        } while (opcao != 0);
    }

    static void Adicionar()
    {
        Console.Write("Nome do exercício: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome inválido!");
            return;
        }

        if (exercicios.ContainsKey(nome))
        {
            Console.WriteLine("Exercício já existe!");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        Console.Write("Carga (kg): ");
        if (!double.TryParse(Console.ReadLine(), out double carga) || carga < 0)
        {
            Console.WriteLine("Carga inválida!");
            return;
        }

        Console.Write("Repetições: ");
        if (!int.TryParse(Console.ReadLine(), out int reps) || reps < 1)
        {
            Console.WriteLine("Repetições inválidas!");
            return;
        }

        exercicios[nome] = (grupo, carga, reps);

        Console.WriteLine("Exercício adicionado!");
    }

    static void Listar()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        foreach (var item in exercicios)
        {
            Console.WriteLine($"{item.Key} - {item.Value.grupo} - {item.Value.carga} kg - {item.Value.reps} reps");
        }
    }

    static void Buscar()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o nome: ");
        string nome = Console.ReadLine();

        if (exercicios.TryGetValue(nome, out var ex))
        {
            Console.WriteLine($"{nome} - {ex.grupo} - {ex.carga} kg - {ex.reps} reps");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }

    static void Filtrar()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupoBusca = Console.ReadLine();

        var resultados = exercicios
            .Where(x => x.Value.grupo.Equals(grupoBusca, StringComparison.OrdinalIgnoreCase));

        if (!resultados.Any())
        {
            Console.WriteLine("Nenhum exercício encontrado.");
            return;
        }

        foreach (var item in resultados)
        {
            Console.WriteLine(item.Key);
        }
    }

    static void CalcularCargaTotal()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        double total = exercicios.Sum(x => x.Value.carga);
        Console.WriteLine($"Carga total: {total} kg");
    }

    static void MaisPesado()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        var maisPesado = exercicios.OrderByDescending(x => x.Value.carga).First();

        Console.WriteLine($"Mais pesado: {maisPesado.Key} - {maisPesado.Value.carga} kg");
    }

    static void Remover()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Nome do exercício a remover: ");
        string nome = Console.ReadLine();

        if (exercicios.Remove(nome))
        {
            Console.WriteLine("Exercício removido!");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }
}