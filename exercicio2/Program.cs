int time1, time2, continuar;
string nome1, nome2;


Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|   Bem vindo Usuario   |");
Console.WriteLine("-------------------------");
Console.WriteLine("");
Console.WriteLine("");
do
{

    Console.WriteLine("Insira o nome do primeiro time");
    Console.WriteLine("");
    Console.WriteLine("");
    nome1 = Console.ReadLine();
    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine("Insira o nome do segundo time");
    Console.WriteLine("");
    Console.WriteLine("");
    nome2 = Console.ReadLine();
    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine($"Quantos gols o {nome1} fez?");
    Console.WriteLine("");
    Console.WriteLine("");
    time1 = int.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine($"Quantos gols o {nome2} fez?");
    Console.WriteLine("");
    Console.WriteLine("");
    time2 = int.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    if (time1 > time2)
    {
        Console.WriteLine($"O {nome1} ganhou do {nome2}");
    }
    else if (time1 < time2)
    {
        Console.WriteLine($"O {nome2} ganhou do {nome1}");
    }
    else
    {
        Console.WriteLine($"O {nome1} e o {nome2} empataram");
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