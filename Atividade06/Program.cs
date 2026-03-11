double cel, fah, kel;
int opcoes;

Console.WriteLine("ESCOLHA PARA QUAL ESCALA TERMOGRÁFICA DESEJA CONVERTER: ");
Console.WriteLine("1- FAHRENHEIT  | 2- KELVIN");
opcoes = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o valor em Celsius");
cel = double.Parse(Console.ReadLine());

switch (opcoes)
{
    case 1:
    fah = cel * 1.8 + 32;
    Console.WriteLine($"{cel} Celsius = {fah} Fahreinheit");
    break;

    case 2: 
    kel = cel + 273.15;
    Console.WriteLine($"{cel} Celsius = {kel} Kelvin");
    break;

    default:
    Console.WriteLine("Opção Inválida");
    break;
}