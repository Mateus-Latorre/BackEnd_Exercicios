float n1, n2, n3, n4, media, frequencia, continuar;
string nome = "";



Console.WriteLine("");
Console.WriteLine("");
Console.WriteLine("-------------------------");
Console.WriteLine("|   Bem vindo Usuario   |");
Console.WriteLine("-------------------------");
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
} else
if (media >= 7)
{
    Console.WriteLine("O(A) " + (nome) + " foi Aprovado");
} else if (media < 3)
{
    Console.WriteLine("O(A) " + (nome) + " foi Reprovado");
} else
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