//Exemplo 01 - TryCatch
// o bloco Try tenta executar o código
// O bloco catch captura a exceção
// e permite tratar o erro
/*
try
{
    Console.WriteLine("Digite o numerador: ");
    int numerador = int.Parse(Console.ReadLine());

    Console.WriteLine("Digite o denominador: ");
    int denominador = int.Parse(Console.ReadLine());

    int resultado = numerador / denominador;

    Console.WriteLine($"O resultado da divisão é: {resultado}");
}
catch (DivideByZeroException)
{
    Console.WriteLine("Erro: Divisão por zero não é permitida.");
}
catch (FormatException)
{
    Console.WriteLine("Erro: Por favor, digite números válidos.");
}
Console.ReadKey();
*/

//Desconto no cinema
/*
int idade;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade);

char estudante;
Console.WriteLine("Você é estudante? (S/N)");
char.TryParse(Console.ReadLine(), out estudante);

// Estrutura if-else
Console.WriteLine("\n Verificação cm if-else: ");

if (idade < 12 || estudante == 'S' || idade > 60)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Você pode pagar meia");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Você tem que pagar inteira");
}
Console.ResetColor();
*/

//Acesso ao jogo online
//Peça a idade e se o usuário possui assinatura (true ou false).
//Se tiver assinatura e for maior de 16 anos, pode jogar.
//Se não tiver assinatura, mas for maior de 18 anos, também pode jogar.
//Senão, o acesso é negado.
/*
int idade;
Console.WriteLine("Digite sua idade: ");
int.TryParse(Console.ReadLine(), out idade);

char assinatura;
Console.WriteLine("Você é possui assinatura? (S/N)");
char.TryParse(Console.ReadLine(), out assinatura);

// Estrutura if-else
Console.WriteLine("\n Verificação cm if-else: ");

if (idade > 16 && assinatura == 'S' || idade > 18)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Você pode jogar");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Você não tem permissão para jogar");
}
Console.ResetColor();
*/

//Aprovado, Recuperação ou Reprovado
//Peça 3 notas e calcule média final do aluno.
// Se a nota for maior ou igual a 7, exiba: &quot; Aluno aprovado&quot;.
// Se a nota estiver entre 5 e 6.9, exiba: &quot; Aluno em recuperação&quot;.
// Se a nota for menor que 5, exiba: &quot; Aluno reprovado&quot;.

int nota1, nota2, nota3;
Console.WriteLine("Digite a primeira nota: ");
int.TryParse(Console.ReadLine(), out nota1);

Console.WriteLine("Digite a segunda nota: ");
int.TryParse(Console.ReadLine(), out nota2);

Console.WriteLine("Digite a terceira nota: ");
int.TryParse(Console.ReadLine(), out nota3);

double media = (nota1 + nota2 + nota3) / 3;

if (media >= 7)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(" Aluno Aprovado!");
}
else if (media >= 5 && media <= 6.9)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Aluno em recuperação.");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Aluno reprovado.");
}
Console.ResetColor();