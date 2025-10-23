void exercicio1()
{
    double salario, totalGasto;
    int continuar;


    Console.WriteLine("");
    Console.WriteLine("");
    Console.WriteLine("--------------------------");
    Console.WriteLine("|Bem vindo ao exercício 1|");
    Console.WriteLine("--------------------------");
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
}
void exercicio2()
{
    int time1, time2, continuar;
    string nome1, nome2;


    Console.WriteLine("");
    Console.WriteLine("");
    Console.WriteLine("--------------------------");
    Console.WriteLine("|Bem vindo ao exercício 2|");
    Console.WriteLine("--------------------------");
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
}
void exercicio3()
{
    double L1, L2, L3;
    int continuar;


    Console.WriteLine("");
    Console.WriteLine("");
    Console.WriteLine("--------------------------");
    Console.WriteLine("|Bem vindo ao exercício 3|");
    Console.WriteLine("--------------------------");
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
}
void exercicio4()
{
    int senha = 1234;
    int tentativa, continuar;

    Console.WriteLine("");
    Console.WriteLine("");
    Console.WriteLine("--------------------------");
    Console.WriteLine("|Bem vindo ao exercício 4|");
    Console.WriteLine("--------------------------");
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

}
void exercicio5()
{
    int macas, continuar;
    double preco;


    Console.WriteLine("");
    Console.WriteLine("");
    Console.WriteLine("--------------------------");
    Console.WriteLine("|Bem vindo ao exercício 5|");
    Console.WriteLine("--------------------------");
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

}
void exercicio6()
{
    float n1, n2, n3, n4, media, frequencia, continuar;
    string nome = "";



    Console.WriteLine("");
    Console.WriteLine("");
    Console.WriteLine("--------------------------");
    Console.WriteLine("|Bem vindo ao exercício 6|");
    Console.WriteLine("--------------------------");
    Console.WriteLine("");
    Console.WriteLine("");
    do
    {

        Console.WriteLine("Qual o nome do aluno");
        Console.WriteLine("");
        Console.WriteLine("");
        nome = Console.ReadLine();
        Console.WriteLine("");
        Console.WriteLine("");

        Console.WriteLine("Digite a nota de Matemática:");
        Console.WriteLine("");
        Console.WriteLine("");
        n1 = float.Parse(Console.ReadLine());
        Console.WriteLine("");
        Console.WriteLine("");

        Console.WriteLine("Digite a nota de Português:");
        Console.WriteLine("");
        Console.WriteLine("");
        n2 = float.Parse(Console.ReadLine());
        Console.WriteLine("");
        Console.WriteLine("");

        Console.WriteLine("Digite a nota de História:");
        Console.WriteLine("");
        Console.WriteLine("");
        n3 = float.Parse(Console.ReadLine());
        Console.WriteLine("");
        Console.WriteLine("");

        Console.WriteLine("Digite a nota de Ciências:");
        Console.WriteLine("");
        Console.WriteLine("");
        n4 = float.Parse(Console.ReadLine());
        Console.WriteLine("");
        Console.WriteLine("");

        Console.WriteLine("Digite a frequência (sem %):");
        Console.WriteLine("");
        Console.WriteLine("");
        frequencia = float.Parse(Console.ReadLine());
        Console.WriteLine("");
        Console.WriteLine("");

        media = (n1 + n2 + n3 + n4) / 4;

        if (frequencia < 75)
        {
            Console.WriteLine($"O aluno(a) {nome} foi Reprovado(a)");
        }
        else
        if (media >= 7)
        {
            Console.WriteLine("O(A) " + (nome) + " foi Aprovado");
        }
        else if (media < 3)
        {
            Console.WriteLine("O(A) " + (nome) + " foi Reprovado");
        }
        else
        {
            Console.WriteLine("O(A )" + (nome) + " esta de Recuperação");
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
}
void sair()
{
    Console.WriteLine("-------------------------");
    Console.WriteLine("|    Até mais Usuario   |");
    Console.WriteLine("-------------------------");
}
void opcaoinvalida()
{
    Console.WriteLine("----------------------------------------");
    Console.WriteLine("|ERRO, o exercício escolhido não existe|");
    Console.WriteLine("----------------------------------------");
}
int exercicio;

Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|      Bem vindo á      |");
Console.WriteLine("|   lista de exercício  |");
Console.WriteLine("-------------------------");
Console.WriteLine("");
Console.WriteLine("");
do
{
    Console.WriteLine("Escolha um exercício abaixo:");
    Console.WriteLine("1- Exercício 1");
    Console.WriteLine("2- Exercício 2");
    Console.WriteLine("3- Exercício 3");
    Console.WriteLine("4- Exercício 4");
    Console.WriteLine("5- Exercício 5");
    Console.WriteLine("6- Exercício 6");
    Console.WriteLine("0-Sair");
    Console.WriteLine("");
    Console.WriteLine("");
    exercicio = int.Parse(Console.ReadLine());
    Console.WriteLine("");
    Console.WriteLine("");

    switch (exercicio)
    {
        case 1:
            exercicio1();
            break;
        case 2:
            exercicio2();
            break;
        case 3:
            exercicio3();
            break;
        case 4:
            exercicio4();
            break;
        case 5:
            exercicio5();
            break;
        case 6:
            exercicio6();
            break;
        case 0:
            sair();
            break;
        default:
            opcaoinvalida();
            break;
    }

    Thread.Sleep(1000);

} while (exercicio != 0);
