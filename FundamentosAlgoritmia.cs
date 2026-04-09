
namespace FundamentosAlgoritmia;

public class AlunoExercicioRevisao
{
  public void ExecutarExercicioRevisao()
  {
    Console.WriteLine("\n📘 EXERCÍCIOS GERAIS DE REVISÃO");
    Console.WriteLine("====================\n");

    // ===================================================
    // EXERCÍCIO 1
    // ===================================================
    Console.WriteLine("📝 Exercício 1");

    int numero = -5;

    if (numero > 0)
    {
      Console.WriteLine("Número positivo");
    }
    else
    {
      Console.WriteLine("Número negativo ou zero");
    }

    Console.WriteLine();

    // ===================================================
    // EXERCÍCIO 2
    // ===================================================
    Console.WriteLine("📝 Exercício 2");

    int num1 = 10;
    int num2 = 7;

    if (num1 > num2)
    {
      Console.WriteLine($"{num1} é maior que {num2}");
    }
    else
    {
      Console.WriteLine($"{num2} é maior que {num1}");
    }

    Console.WriteLine();

    // ===================================================
    // EXERCÍCIO 3
    // ===================================================
    Console.WriteLine("📝 Exercício 3");

    double valorCompra = 120;

    double desconto = (valorCompra > 100) ? valorCompra * 0.10 : 0;

    Console.WriteLine($"Desconto: {desconto}");

    Console.WriteLine();

    // ===================================================
    // EXERCÍCIO 4
    // ===================================================
    Console.WriteLine("📝 Exercício 4");

    int idade = 15;

    if (idade < 12)
    {
      Console.WriteLine("Criança");
    }
    else if (idade < 18)
    {
      Console.WriteLine("Adolescente");
    }
    else
    {
      Console.WriteLine("Adulto");
    }

    Console.WriteLine();

    // ===================================================
    // EXERCÍCIO 5
    // ===================================================
    Console.WriteLine("📝 Exercício 5");

    int opcao = 2;

    switch (opcao)
    {
      case 1:
        Console.WriteLine("Novo jogo");
        break;

      case 2:
        Console.WriteLine("Carregar jogo");
        break;

      case 3:
        Console.WriteLine("Sair");
        break;

      default:
        Console.WriteLine("Opção inválida");
        break;
    }

    Console.WriteLine();

    // ===================================================
    // EXERCÍCIO 6
    // ===================================================
    Console.WriteLine("📝 Exercício 6");

    int idadePessoa = 20;
    bool temConvite = true;

    bool podeEntrar = idadePessoa >= 18 && temConvite;

    Console.WriteLine($"pode entrar? {podeEntrar}");
  }
}