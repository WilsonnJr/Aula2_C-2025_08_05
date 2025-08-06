class Program
{
    public static void Main(string[] args)
    {
        //Menu para cada exemplo de aula
        // 1 - exemplo IF
        //2 - exemplo Foreach
        //0 - Sair
        string textoMenu = "1 - exemplo IF \n 2 - exemplo FOREACH \n 0 - sair \n";
        int option = 0;
        do
        {
            Console.WriteLine(textoMenu + "Digite a opção: ");
            option = int.Parse(Console.ReadLine());
            switch (option)
            {

                case 1:

                    //Verificar se o usuário tem 18 ano ou mais e estar acompanhado por 4 pessoas
                    Console.WriteLine("Digite sua idade");
                    // string idadeTexto = Console.ReadLine();// retorna string
                    // int idade = int.Parse(idadeTexto);
                    int idade = int.Parse(Console.ReadLine());

                    Console.WriteLine("Quantos acompanhantes voce tem ?");
                    int pessoas = int.Parse(Console.ReadLine());
                    if (idade >= 18 && idade == 4)
                    {
                        Console.WriteLine("Acesso Liberado!");
                    }
                    else
                    {
                        Console.WriteLine("Acesso Negado");
                    }

                    break;
                case 2:
                    Console.WriteLine("Quantos números da série de Fibonacci deseja visualizar? ");
                    int quantidade = int.Parse(Console.ReadLine());
                    List<int> fibNumbers = new() { 0, 1 };
                    // Gera a sequência até atingir a quantidade desejada
                    for (int i = 2; i < quantidade; i++)//começamos em 2 pois ja temos as posições 0 e 1
                    {
                        int proximo = fibNumbers[i - 1] + fibNumbers[i - 2];
                        fibNumbers.Add(proximo);
                    }

                    Console.WriteLine("Sequência de Fibonacci:");
                    foreach (int item in fibNumbers) 
                    {
                        Console.Write(item + " ");
                    }
                    Console.WriteLine(); 
                    break;

            }


        } while (option != 0);



    }
}