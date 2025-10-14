// See https://aka.ms/new-console-template for more information
using System.Diagnostics.Contracts;
using System.Formats.Asn1;
using System.Runtime.InteropServices;

Console.WriteLine("Hello, World!");
#region questao 01
/*
double a, b, c, p, area;
Console.WriteLine("digite o valor do lado a: ");
a = double.Parse(Console.ReadLine()!);
Console.WriteLine("digite o valor dolado b:");
b = double.Parse(Console.ReadLine()!);
Console.WriteLine("o valor dos lados do triangulo é: ");
c = double.Parse(Console.ReadLine()!);
p = (a + b + c) / 2;
area = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
Console.WriteLine($"a area do triangulo é: {area:F2}");
*/
#endregion

#region questao 02
/*
float horastrabalhadas;
decimal valorhora;
Console.WriteLine("digite as horas: ");
horastrabalhadas = float.Parse(Console.ReadLine()!);
Console.WriteLine("digite o valor da hora trabalhada: ");
valorhora = decimal.Parse(Console.ReadLine()!);
decimal salario = (decimal)horastrabalhadas * valorhora;
Console.WriteLine($"o salario bruto é: {salario:F2}");
*/
#endregion
#region questao 03
/*
double velocidade, tempo, distancia;
Console.WriteLine("digite a velocidade media: ");
velocidade = double.Parse(Console.ReadLine()!);
Console.WriteLine("Digite o tempo percorrido na vaigem:");
tempo = double.Parse(Console.ReadLine()!);
distancia = velocidade * tempo;
Console.WriteLine($"a distancia percorrida é: {distancia}");
*/
#endregion
#region questao 04
/*
int raio;
Console.WriteLine("digite o raio da esfera:");
raio = int.Parse(Console.ReadLine()!);
double volume = (4.0 / 3) * Math.PI * Math.Pow(raio, 3);    
Console.WriteLine($"o volume da esfera é: {volume:F2}");
*/
#endregion
#region questao 05
/*
float fahrenheit;
Console.WriteLine("digite a temperatura em fahrenheit: ");
fahrenheit = float.Parse(Console.ReadLine()!);
float celsius = (fahrenheit - 32) / 5/9f;
Console.WriteLine($"a temperatura em celsius é: {celsius:F2}");
*/
#endregion
#region questao 06
/*
double n1, n2, n3, n4, mediapeso;
Console.Write("digite a primeira nota: ");
n1 = double.Parse(Console.ReadLine()!);
Console.Write("digite asegunda nota: ");
n2 = double.Parse(Console.ReadLine()!);
Console.Write("digite a terceira nota: ");
n3 = double.Parse(Console.ReadLine()!);
Console.Write("digite a quarta nota: ");
n4 = double.Parse(Console.ReadLine()!);
mediapeso = ((n1 * 1) + (n2 * 2) + (n3 * 3) + (n4 * 4));
Console.WriteLine($"a media ponderada é: {mediapeso / 10:F2}");
*/
#endregion
#region atv7
/*
decimal valor, imposto;
Console.WriteLine("digite o valor do produto: ");
valor = decimal.Parse(Console.ReadLine()!);
imposto = valor * 0.07m;
Console.WriteLine($"o valor do imposto é: {imposto:F2}");
*/
#endregion

#region questao 08
/*
int segundos, horas, minutos;
Console.WriteLine("digite o tempo em segundos: ");
segundos = int.Parse(Console.ReadLine()!);
horas = segundos / 3600;
minutos = (segundos % 3600) / 60;
segundos = segundos % 60;
Console.WriteLine($"o tempo em horas, minutos e segundos é: {horas}h {minutos}m {segundos}s");
*/
#endregion

#region questao 09
/*
double y, x, hipotenusa;
Console.WriteLine("digite o valor do cateto oposto:");
y = double.Parse(Console.ReadLine()!);
Console.WriteLine("digite o valor do cateto adjacente:");
x = double.Parse(Console.ReadLine()!);
hipotenusa = Math.Sqrt((y * y) + (x * x));
Console.WriteLine($"o valor da hipotenusa é: {hipotenusa:F2}");
*/
#endregion
#region atv10
/*
float distancia, tempo, velocidade;
Console.WriteLine("digite a distancia percorrida : ");
distancia = float.Parse(Console.ReadLine()!);
Console.WriteLine("digite o tempo gasto na viagem: ");
tempo = float.Parse(Console.ReadLine()!);
velocidade = (distancia / 1000) / (tempo / 3600);
Console.WriteLine($"a velocidade media é: {velocidade:F2} km/h");
*/
#endregion
