int opcoes; 
double resultado, real;
double dolar = 5.24;
double euro = 0.16;
double peso = 266.81;
double iene = 29.56;




Console.WriteLine("ESCOLHA A MOEDA PARA QUAL GOSTARIA DE REALIZAR A CONVERSÃO (Valores referentes a 18/02/26)");
Console.WriteLine("1-DÓLAR AMERICANO 2-EURO 3-PESO ARGENTINO 4-IENE JAPONÊS");
opcoes = int.Parse(Console.ReadLine());
Console.WriteLine("Digite o valor em REAL que deseja converter: ");
real = double.Parse(Console.ReadLine());

switch (opcoes)
{
    case 1:
        resultado = real * dolar;
        Console.WriteLine($"R${real} = ${resultado}");
        break;

    case 2:
        resultado = real * euro;
        Console.WriteLine($"R${real} = €{resultado}");
        break;

    case 3:
        resultado = real * peso;
        Console.WriteLine($"R${real} = ${resultado}");
        break;

    case 4:
        resultado = real * iene;
        Console.WriteLine($"R${real} = ¥{resultado}");
        break;

    default:
        Console.WriteLine("Você não escolheu nenhuma opção! :(");
        break;
    
}