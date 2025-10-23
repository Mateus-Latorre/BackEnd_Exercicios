double salario, totalGasto;
int continuar;


Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|   Bem vindo Usuario   |");
Console.WriteLine("-------------------------");
Console.WriteLine("");
Console.WriteLine("");
do
{
    Console.WriteLine("");
    Console.WriteLine("");
    Console.WriteLine("Informe seu sálario:");
    Console.WriteLine("");
    Console.WriteLine("");
    salario = double.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine("Informe o total gasto:");
    Console.WriteLine("");
    Console.WriteLine("");
    totalGasto = double.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    if (salario >= totalGasto)
    {
        Console.WriteLine("Você esta dentro do orçamento");
    }
    else
    {
        Console.WriteLine("O orçamento foi estourado");
    }
    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine("Deseja continuar no sistema?");
    Console.WriteLine("1-Sim");
    Console.WriteLine("2-Não");
    continuar = int.Parse(Console.ReadLine());
} while (continuar == 1);

Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|    Até mais Usuario   |");
Console.WriteLine("-------------------------");
Console.WriteLine("");
Console.WriteLine("");