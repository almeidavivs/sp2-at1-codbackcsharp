Console.WriteLine("Vamos converter Celcius para Fahrenheit!");

float Cel, Fah, Mult;

Console.WriteLine("Diga-me quantos graus Celsius está em sua cidade: ");
Cel = float.Parse(Console.ReadLine());

Mult = Cel * 1.8;
Fah = Mult + 32;

Console.Write(Fah + " º Fahrenheit");