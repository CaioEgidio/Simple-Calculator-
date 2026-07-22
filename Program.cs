
Console.WriteLine("==Calculadora==");

Console.WriteLine("Digite o primeiro numero:");
double numero1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite sua operação(+,-,*,/):");
string operacao = Console.ReadLine()!;

Console.WriteLine("Digite o segundo numero:");
double numero2 = Convert.ToDouble(Console.ReadLine());

double resultado; 
if (operacao == "+")
{
    resultado = numero1 + numero2;
}
else if (operacao == "-")
{
    resultado = numero1 - numero2;
}
else if (operacao == "*")
{
    resultado = numero1 * numero2;
}
else if (operacao == "/")
{
    resultado = numero1 / numero2;
}
else
{
    Console.WriteLine("Operação invalida!");
    return;
}

Console.WriteLine($"Resultado: {resultado}");

