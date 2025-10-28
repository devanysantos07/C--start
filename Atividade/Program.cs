// See https://aka.ms/new-console-template for more information
#region atividade 1
/*
int numero ;
Console.WriteLine("digite um numero : ");
numero = int.Parse(Console.ReadLine()!);
if (numero % 2 == 0)
{
    Console.WriteLine("o numero é par");
}
else
{
    Console.WriteLine("o numero é impar");
}
*/
#endregion

#region atividade 2
/*
int idade;
Console.WriteLine("digite sua idade:");
idade = int.Parse(Console.ReadLine()!);
if  (idade >= 18)
{
    Console.WriteLine("você é maior de idade");
}
else
{
    Console.WriteLine("você é menor de idade");
}
*/
#endregion
#region atividade 3
/*
double nota;
Console.WriteLine("digote a nota do aluno:");
nota = double.Parse(Console.ReadLine()!);
if (nota >= 7)
{
    Console.WriteLine("aprovado");
}
else
{
    Console.WriteLine("reprovado");
}
Console.WriteLine();
*/
#endregion
#region atividade 4

/*
int numero1;
Console.WriteLine("digite um numero:");
numero1 = int.Parse(Console.ReadLine()!);
if (numero1 > 0)
{
    Console.WriteLine("o numero é positivo");

}
else if (numero1 < 0)
{
    Console.WriteLine("o numero é negativo");
}
else
{
    Console.WriteLine("o numero é zero");
}
*/
#endregion
#region Atividade 5

char letra;
Console.WriteLine("informe uma letra");
letra = char.Parse(Console.ReadLine()!);
switch (letra)
{
    case 'a':
    case 'e':
    case 'i':
    case 'o':
    case 'u':
        Console.WriteLine("vogal");
        break;

}
#endregion
