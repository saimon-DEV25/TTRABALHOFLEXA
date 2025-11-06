
string nome1 = "Lucas";
int idade1 = 25;
double altura = 1.75;
bool programador = true;

Console.WriteLine("Nome: " + nome1);
Console.WriteLine("Idade: " + idade1);
Console.WriteLine("Altura: " + altura);
Console.WriteLine("É programador? " + programador);

Console.Write("\nDigite seu nome: ");
string nome = Console.ReadLine();
Console.Write("Digite sua idade: ");
int idade = int.Parse(Console.ReadLine());

Console.WriteLine($"Olá, {nome}! Você tem {idade} anos.");

int a = 10;
int b = 5;

Console.WriteLine($"\nSoma: {a + b}");
Console.WriteLine($"Subtração: {a - b}");
Console.WriteLine($"Multiplicação: {a * b}");
Console.WriteLine($"Divisão: {a / b}");
Console.WriteLine($"Resto da divisão: {a % b}");

Console.Write("\nDigite o número do dia da semana (1 a 7): ");
int dia = int.Parse(Console.ReadLine());

switch (dia)
{
    case 1:
        Console.WriteLine("Domingo");
        break;
    case 2:
        Console.WriteLine("Segunda-feira");
        break;
    case 3:
        Console.WriteLine("Terça-feira");
        break;
    case 4:
        Console.WriteLine("Quarta-feira");
        break;
    case 5:
        Console.WriteLine("Quinta-feira");
        break;
    case 6:
        Console.WriteLine("Sexta-feira");
        break;
    case 7:
        Console.WriteLine("Sábado");
        break;
    default:
        Console.WriteLine("Número inválido!");
        break;
}

for (int i = 1; i <= 5; i++)
{
    Console.WriteLine("Número: " + i);
}

int contador = 1;
while (contador <= 5)
{
    Console.WriteLine("Contando: " + contador);
    contador++;
}

double[] notas = new double[3];
double soma = 0;

for (int i = 0; i < notas.Length; i++)
{
    Console.Write($"Digite a nota {i + 1}: ");
    notas[i] = double.Parse(Console.ReadLine());
    soma += notas[i];
}

double media = soma / notas.Length;

Console.WriteLine($"\nMédia final: {media:F2}");

if (media >= 7)
    Console.WriteLine("Aprovado!");
else if (media >= 5)
    Console.WriteLine("Recuperação.");
else
    Console.WriteLine("Reprovado.");

