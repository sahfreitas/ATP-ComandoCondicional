/*
1. Construa um programa que lê uma opção conforme
abaixo (usar estrutura SWITCH) e o salário atual do
funcionário, calcula e exibe o novo salário:
 A = aumento de 8% no salário;
 B = aumento de 11% no salário;
 C = aumento fixo no salário (de R$ 550,00 se o salário atual
for até R$ 2000 e de R$ 400,00 se o salário atual for maior
que R$ 2000).
*/
/*
char opcao;
double salario, novosalario;

Console.WriteLine("Digite seu salário: "); 
salario =  double.Parse(Console.ReadLine());
Console.WriteLine("Digite o setor A, B ou C: "); 
opcao = char.Parse(Console.ReadLine());

switch (opcao) {
 case 'A':
    novosalario = salario*1.08;
    Console.WriteLine($"Seu novo salário é: {novosalario:C} ");
    break;

 case 'B':
    novosalario = salario*1.11;
    Console.WriteLine($"Seu novo salário é: {novosalario:C} ");
    break;

 case 'C':
    if (salario <= 2000){
        novosalario = salario + 550;
        Console.WriteLine($"Seu novo salário é: {novosalario:C} ");
    }
    else {
        novosalario = salario + 400;
        Console.WriteLine($"Seu novo salário é: {novosalario:C} ");
    }
    break;
 default: Console.WriteLine("Número inválido"); break;
}
*/
/*
2. Faça um programa para calcular e imprimir o valor de Y,
dado um valor de X:
*/
/*
double x, y;
Console.WriteLine("Digite o valor de X para descobrir o valor de Y:");
x = double.Parse(Console.ReadLine());

if(x <= 1){
    y = 1;
    Console.WriteLine($"Y é: {y}");
}
else if(x <=2){
    y = 2;
    Console.WriteLine($"Y é: {y}");
}
else if(x <= 3){
    y = Math.Pow(x,2);
    Console.WriteLine($"Y é: {y}");
}
else{
    y = Math.Pow(x,3);
    Console.WriteLine($"Y é: {y}");
}
*/

/*
3. Crie um programa que simule uma calculadora simples. O
usuário deve fornecer dois números e uma operação
(adição, subtração, multiplicação, divisão). O programa deve
executar a operação correspondente e exibir o resultado.
*/

char operacao;
double num1, num2, resultado;

Console.WriteLine("Digite seu primeiro numero: "); 
num1 =  double.Parse(Console.ReadLine());
Console.WriteLine("Digite seu segundo numero: "); 
num2 =  double.Parse(Console.ReadLine());

Console.WriteLine("Digite o tipo de operacao '+', '-', '/' '*': "); 
operacao =  char.Parse(Console.ReadLine());

switch (operacao) {
 case '+':
    resultado = num1 + num2 ;
    Console.WriteLine($"{num1} + {num2} = {resultado}"); 
    break;

 case '-':
    resultado = num1 - num2 ;
    Console.WriteLine($"{num1} - {num2} = {resultado}"); 
    break;

 case '*':
    resultado = num1 * num2 ;
    Console.WriteLine($"{num1} * {num2} = {resultado}");
    break;

 case '/':
    resultado = num1 / num2 ;
    Console.WriteLine($"{num1} / {num2} = {resultado}");
    break;

 default: Console.WriteLine("Operação inválida"); break;
}