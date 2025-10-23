int macas, continuar;
double preco;


Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|   Bem vindo Usuario   |");
Console.WriteLine("-------------------------");
Console.WriteLine("");
Console.WriteLine("");
do
{

    Console.WriteLine("Quantas maçãs deseja comprar?");
    Console.WriteLine("");
    Console.WriteLine("");
    macas = int.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    if (macas < 12)
    {
        preco = macas * 0.30;
    }
    else
    {
        preco = macas * 0.25;
    }

    Console.WriteLine($"Você comprou {macas} maçãs");
    Console.WriteLine($"O valor total da compra foi de R${preco}");
    Console.WriteLine("");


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
