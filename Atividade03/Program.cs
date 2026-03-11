Console.WriteLine("Seja Bem-Vindo ao Sistema de Notas do Colégio TVGlobinho!");

string nome;
double nota1, nota2, nota3, soma, resultado;

Console.WriteLine("Insira o nome do aluno: ");
nome = Console.ReadLine();
Console.WriteLine("Insira a primeira nota: ");
nota1 = double.Parse(Console.ReadLine());
Console.WriteLine("Insira a segunda nota: ");
nota2 = double.Parse(Console.ReadLine());
Console.WriteLine("Insira a terceira nota: ");
nota3 = double.Parse(Console.ReadLine());

soma = nota1 + nota2 + nota3;
resultado = soma / 3;

Console.WriteLine("A média do aluno é: " + resultado);

if (resultado >= 6)
{
    Console.WriteLine("O aluno foi aprovado!");
}
else
{
    Console.WriteLine("O aluno foi reprovado!");
}