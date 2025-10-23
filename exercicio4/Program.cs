int senha = 1234;
int tentativa, continuar;

Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|   Bem vindo Usuario   |");
Console.WriteLine("-------------------------");
Console.WriteLine("");
Console.WriteLine("");

do
{

    Console.WriteLine("Digite sua senha:");
    Console.WriteLine("");
    Console.WriteLine("");
    tentativa = int.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");


    if (tentativa == senha)
    {
        Console.WriteLine("ACESSO PERMITIDO");
    }
    else
    {
        Console.WriteLine("ACESSO NEGADO");
        Console.WriteLine("Tente novamente:");
        Console.WriteLine("");
        Console.WriteLine("");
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
