double L1, L2, L3;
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


    Console.WriteLine("Informe a medida do primeiro lado:");
    Console.WriteLine("");
    Console.WriteLine("");
    L1 = double.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine("Informe a medida do segundo lado:");
    Console.WriteLine("");
    Console.WriteLine("");
    L2 = double.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    Console.WriteLine("Informe a medida do Terceiro lado:");
    Console.WriteLine("");
    Console.WriteLine("");
    L3 = double.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    if (L1 == L2 && L3 == L1)
    {
        Console.WriteLine("O Triângulo é Equilatero");
    }
    else if ((L1 == L2 && L1 != L3) || (L1 == L3 && L1 != L2) || (L2 == L3 && L2 != L1))
    {
        Console.WriteLine("O Triângulo é Isóceles");
    }
    else
    {
        Console.WriteLine("O Triângulo é Escaleno");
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