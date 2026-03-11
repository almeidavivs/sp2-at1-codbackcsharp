double opcoes, num1, num2, soma, sub, mult, div, result;

Console.WriteLine("Seja bem-vindo!");
Console.WriteLine("OPÇÕES DE CÁLCULO: ");
Console.Write("1- SOMA   ");
Console.Write("2- SUBTRAÇÃO   ");
Console.Write("3- MULTIPLICAÇÃO   ");
Console.WriteLine("4- DIVISÃO");
Console.WriteLine("ESCOLHA O CÁLCULO QUE DESEJA FAZER: ");
opcoes = double.Parse(Console.ReadLine());

Console.WriteLine("Digite o primeiro número: ");
num1 = double.Parse(Console.ReadLine());
Console.WriteLine("Digite o segundo número: ");
num2 = double.Parse(Console.ReadLine());

switch (opcoes)
{
    case 1:
        soma = num1 + num2;
        result = soma;
        Console.WriteLine("O resultado é: " + result);
        break;

    case 2:
        sub = num1 - num2;
        result = sub;
        Console.WriteLine("O resultado é: " + result);
        break;

    case 3:
        mult = num1 * num2;
        result = mult;
        Console.WriteLine("O resultado é: " + result);
        break;

    case 4:
        div = num1 / num2;
        result = div;
        Console.WriteLine("O resultado é: " + result);
        break;
    
}