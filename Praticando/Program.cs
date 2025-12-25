namespace Praticando;


public class program
{

    public static void Main()
    {
        Console.WriteLine("=======CALCULADORA SIMPLES=======");

        Console.WriteLine("Digite o primeiro número: ");
        int number1 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Digite o segundo número: ");
        int number2 = Convert.ToInt32(Console.ReadLine());

        int sun = number1 + number2;
        int subtration = number1 - number2;
        int multiplication = number2 * number1;
        int division = number1 / number2;
        int module = number1 % number2;


        Console.WriteLine("O valor da soma é: " + sun);
        Console.WriteLine("O valor da subtração é: " + subtration);
        Console.WriteLine("O valor da multiplicação é: " + multiplication);
        Console.WriteLine("O valor da divisão é: " + division);
        Console.WriteLine("O resto da divisão é: " + module);
        







        
        


    }









}