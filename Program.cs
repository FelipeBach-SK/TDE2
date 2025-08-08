Console.WriteLine("Digite o primeiro número: ");
double num1 = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Digite o segundo número: ");
double num2 = Convert.ToDouble(Console.ReadLine());

double soma = num1 + num2;
double sub = num1 - num2;
double mult = num1 * num2;
double div = num1 / num2;


Console.WriteLine("A suma de " + num1 + " e " + num2 + " é " + soma);
Console.WriteLine($"A subtração de {num1} e {num2} é {sub}");
Console.WriteLine("A multiplicação de {0} e {1} é {2}", num1, num2, mult);
Console.WriteLine($"A divisão de {num1} e {num2} é {div}");