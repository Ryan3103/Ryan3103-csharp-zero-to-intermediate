class Program
{
    static void Main()
    {
        int pares = 0;
        int impares = 0;
        int soma = 0;
        int maior = 0;
        int menor = 0;
        double media = 0;

        Console.WriteLine("Quantos números deseja informar? ");
        int quantidade = int.Parse(Console.ReadLine());

        for (int i = 0; i < quantidade; i++)
        {
            Console.WriteLine($"Digite o {i + 1}º número: ");
            int numero = int.Parse(Console.ReadLine());

            soma += numero;
            
            //NÚMERO PAR OU ÍMPAR
            if (numero % 2 == 0)
            {
                pares++;
            }
            else
            {
                impares++;
            }

            //MAIOR OU MENOR
            if (i == 0)
            {
                maior = numero;
                menor = numero;
            }

            //NÚMERO MAIOR
            if (numero > maior)
            {
                maior = numero;
            }

            //NÚMERO MENOR
            if (numero < menor)
            {
                menor = numero;
            }
            media = (double)soma / quantidade;
        }
        Console.WriteLine($"Pares: {pares}");
        Console.WriteLine($"Ímpares: {impares}");
        Console.WriteLine($"Soma: {soma}");
        Console.WriteLine($"Maior número: {maior}");
        Console.WriteLine($"Menor número: {menor}");
        Console.WriteLine($"Média: {media}");
    }
}