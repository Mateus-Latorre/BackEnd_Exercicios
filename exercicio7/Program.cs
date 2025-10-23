int opcao;
void opcao1()
{
    Console.WriteLine($"Você escolheu a opção {opcao}");
}

void opcao2()
{
    Console.WriteLine($"Você escolheu a opção {opcao}");
}

void opcao3()
{
    Console.WriteLine($"Você escolheu a opção {opcao}");
}


void opcao0()
{
    Console.WriteLine($"Você escolheu sair - Obrigado por usar o programa");
}

void opcaoinvalida()
{
    Console.WriteLine($"Não temos esta opção {opcao} !!");
}
Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|   Bem vindo Usuario   |");
Console.WriteLine("-------------------------");
Console.WriteLine("");
Console.WriteLine("");
do
{
    Console.WriteLine("Escolha uma opção abaixo:");
    Console.WriteLine("1-Opção 1");
    Console.WriteLine("2-Opção 2");
    Console.WriteLine("3-Opção 3");
    Console.WriteLine("0-Sair");
    Console.WriteLine("");
    Console.WriteLine("");
    opcao = int.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    switch (opcao)
    {
        case 1:
            opcao1();
            break;
        case 2:
            opcao2();
            break;
        case 3:
            opcao3();
            break;
        case 0:
            opcao0();
            break;
        default:
            opcaoinvalida();
            break;
    }

    Thread.Sleep(1000);

} while (opcao != 0);

Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|    Até mais Usuario   |");
Console.WriteLine("-------------------------");
Console.WriteLine("");
Console.WriteLine("");