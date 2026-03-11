Console.WriteLine("Seja bem-vindo ao nosso sistema de cálculos de médias aritméticas! Hoje utilizaremos 3 números");

double num01, num02, num03;

Console.WriteLine("Insira o primeiro número: " );
num01 = double.Parse(Console.ReadLine());
Console.WriteLine("Insira o segundo número: ");
num02 = double.Parse(Console.ReadLine());
Console.Write("Insira o terceiro número: ");
num03 = double.Parse(Console.ReadLine());

double soma =  num01 + num02 + num03;

double resultado = soma / 3;

Console.Write("A média é: " + resultado);
