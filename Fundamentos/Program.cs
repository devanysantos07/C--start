// See https://aka.ms/new-console-template for more information


#region meu primeiro programa 01
using System.IO.Compression;
using System.Net.Http.Headers;
using System.Security.AccessControl;
/*
/// numeros inteiro
int idade = 32;
//numeros quebrados
double peso;
double altura = 1.60;
//texto (conjuto de caracterios)
string nome = "biquinho de fogo";
Console.WriteLine($"digite seu nome {nome}");
//booleano(verdadeiro ou falso)
bool estudante;
bool estudante01 = true;
bool rstudante02 = false;
*/
#endregion


#region tipos de váriaveis 
/*
// inserir dados dentro de uma variavel
Console.WriteLine("digite seu nome: ");
string nome = Console.ReadLine();
Console.WriteLine($"o nome digtado foi:{nome}");
*/
#endregion

#region
/* 
int a;
string nome;

Console.WriteLine($"digite sua idade: ");
a = int.Parse(Console.ReadLine()!); 
Console.WriteLine($"sua idade é: {a}");

Console.WriteLine($"digite sua nome:");
 nome = Console.ReadLine();
Console.WriteLine($"seu nome é: {nome}");
*/
#endregion
#region 
/*
int a, b;
Console.WriteLine("digite o valor: ");
a = int.Parse(Console.ReadLine()!);

Console.WriteLine("digite o valor: ");
b = int.Parse(Console.ReadLine()!);


int c = a + b;
int d = a - b;
int e = a * b;
int f = a / b;

Console.WriteLine($"a soma {a} é {b}: {a+b}");
Console.WriteLine($"a sub {a} é {b}: {a-b}");
Console.WriteLine($"a multi {a} é {b}: {a*b}");
Console.WriteLine($"a divi {a} é {b} : {a/b}");
*/
#endregion

#region atv 1
/*
int y, x;

Console.Write("digite um valor:");
y = int.Parse(Console.ReadLine()!);
Console.Write("digite outro valor:");
x = int.Parse(Console.ReadLine()!);
Console.WriteLine($"a soma entre {y} e {x} é: {y +x}");
*/
#endregion

#region atv 2
/*
float numerof;
double numerod, a;
Console.Write("digite um numero  ");
numerof = float.Parse(Console.ReadLine()!);
Console.Write("digite outro numero  ");
numerod = double.Parse(Console.ReadLine()!);

a = numerof;
Console.WriteLine($"a soma entre {numerof} e {numerod} é: {a + numerod}");
*/
#endregion

#region atv3
/*
char M;
Console.WriteLine("digite um caractere");
M = Console.ReadKey().KeyChar;


Console.WriteLine($"\n o caractere digitado foi: {M}");
*/
#endregion

#region atv4
/*
string nome;
Console.Write("digite seu nome");
nome = Console.ReadLine()!;
Console.WriteLine($"ola,{nome} seja bem vindo");
*/
#endregion

#region atv5
/*
decimal y, x, z;
Console.Write("digite um numero: ");
y = decimal.Parse(Console.ReadLine()!);
Console.Write("digite outro numero: ");
x = decimal.Parse(Console.ReadLine()!);

z = y * x;
Console.WriteLine($" multi entre {y} e {x} é: {z}");
*/
#endregion

#region atv6
/*
int numero, quadrado;
Console.Write("digite um numero: ");
numero = int.Parse(Console.ReadLine()!);
quadrado = numero * numero;
Console.WriteLine($"o quadrado de {numero} é: {quadrado}");
*/
#endregion

#region atv7
/*
double a, b, media;
Console.Write("digite a primeira nota: ");
a = double.Parse(Console.ReadLine()!);
Console.Write("digite a segunda nota: ");
b = double.Parse(Console.ReadLine()!);
Console.WriteLine($"a media entre {a} e {b} é: {(a + b) / 2}");
*/
#endregion

#region atv8
/*
float y;
Console.Write("digite um numero: ");
y = float.Parse(Console.ReadLine()!);
Console.WriteLine($"o resultado {y - 10.5}");
*/
#endregion

#region atv9
/*
string nome;
int idade;
Console.Write("digite seu nome: ");
nome = Console.ReadLine()!;
Console.Write("digite sua idade: ");
idade = int.Parse(Console.ReadLine()!);
Console.WriteLine($"ola {nome}, sua idade é {idade} anos");
*/
#endregion
#region atv10
/*
int numero;
char caractere;
string texto;
Console.WriteLine("digite um numero: ");
numero = int.Parse(Console.ReadLine()!);
Console.WriteLine("digite um caractere: ");
caractere = Console.ReadKey().KeyChar;
Console.WriteLine("\ndigite um texto: ");
texto = Console.ReadLine()!;
Console.WriteLine($"\no numero digitado foi: {numero}, o caractere é: {caractere} e o texto é: {texto}");
*/
#endregion

#region atv11
double n1, n2, n3;
Console.Write("digite a primeira nota: ");
n1 = double.Parse(Console.ReadLine()!);
Console.Write("digite a segunda nota: ");
n2 = double.Parse(Console.ReadLine()!);
Console.Write("digite a terceira nota: ");
n3 = double.Parse(Console.ReadLine()!);
Console.WriteLine($"a media entre {n1}, {n2} e {n3} é: {(n1 + n2 + n3) / 3}");
#endregion

#region atv12
float celcius;
Console.Write("digite a temperatura em celcius: ");
celcius = float.Parse(Console.ReadLine()!);
Console.WriteLine($"a temperatura de {celcius}°C em fahrenheit é: {(celcius * 9 / 5) + 32}°F");
#endregion