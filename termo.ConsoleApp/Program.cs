using System.Security.Cryptography;

namespace termo.ConsoleApp;

class Program
{
    const int quantidadeMaximaTentativas = 5;
    const int tamanhoPalavra = 5;
    static void Main(string[] args)
    {
        string[] palavras =
     [
        "MANGA",
        "CASAL",
        "FELIZ",
        "AMIGO",
        "FUMAR",
        "FAVOR",
        "TIGRE",
        "PEDRA",
        "MAGIA"
    ];

        string palavraSecreta = sortearPalavra(palavras);

        ExibirCabecalho();

        for (int tentativa = 1; tentativa <= quantidadeMaximaTentativas; tentativa++)
        {
            Console.WriteLine($"\nTentativa {tentativa}) de {quantidadeMaximaTentativas}");
            string palavraDigitada = obterTentativaValida(palavras);
        }
    
    
    
    
    
    
    static string sortearPalavra(string[] palavras)
    {
        int palavraSorteeada = RandomNumberGenerator.GetInt32(palavras.Length);
        return palavras[palavraSorteeada];
    }

    }

    private static void ExibirCabecalho()
    {
        Console.WriteLine("===================================");
        Console.WriteLine("         JOGO DO TERMO");
        Console.WriteLine("===================================");
        Console.WriteLine("Descubra a palavra secreta de 5 letras.");
        Console.WriteLine("Cores do feedback:");
        Console.WriteLine("- Vermelho escuro = letra inexistente");
        Console.WriteLine("- Amarelo escuro = letra na posição errada");
        Console.WriteLine("- Verde escuro = letra na posição correta");
    }

    static string obterTentativaValida(string[] palavras)
    {
        while (true)
        {
            Console.Write("\nDigite uma palavra de 5 letras: ");
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("Entrada inválida. Por favor, digite uma palavra.");
                continue;
            }

            string palavraDigitada = entrada.Trim().ToUpper();

            if (palavraDigitada.Length != tamanhoPalavra)
            {
                Console.WriteLine($"A palavra deve conter exatamente {tamanhoPalavra} letras. Tente novamente.");
                continue;
            }

            if (!EhApenasLetras(palavraDigitada))
            {
                Console.WriteLine("A palavra deve conter apenas letras. Tente novamente.");
                continue;
            }

            return palavraDigitada;
        }


    }

    static bool EhApenasLetras(string texto)
    {
        foreach (char letra in texto)
        {
            if (!char.IsLetter(letra))
                return false;

        }
        return true;
    }


    static void EXibirFeedbackColorido(string tentativa, string palavraSecreta)
    {
        bool[] letrasDaPalavraJaUsadas = new bool[tamanhoPalavra];
        Console.Write("\nResultado: ");

        ConsoleColor[] cores = AvaliarTentativa(tentativa, palavraSecreta, letrasDaPalavraJaUsadas);

        for (int i = 0; i < tentativa.Length; i++)
        {
            Console.ForegroundColor = cores[i];
            Console.Write(tentativa[i]);
            Console.ResetColor();
            Console.Write(" ");
        }

        Console.WriteLine();

    }
    
    static ConsoleColor[] AvaliarTentativa(string tentativa, string palavraSecreta, bool[] letrasDaPalavraJaUsadas)
    {
        ConsoleColor[] cores = new ConsoleColor[tamanhoPalavra];

        for (int i = 0; i < tamanhoPalavra; i++)
        {
            if (tentativa[i] == palavraSecreta[i])
            {
                cores[i] = ConsoleColor.DarkGreen;
                letrasDaPalavraJaUsadas[i] = true;
            }

        }
        
        for (int i = 0; i < tamanhoPalavra; i++)
        {
            if (cores[i] == ConsoleColor.DarkGreen)
                continue;

            bool letraEncontrada = false;

            for (int x = 0; x < tamanhoPalavra; x++)
            {
                if (!letrasDaPalavraJaUsadas[x] && tentativa[i] == palavraSecreta[x])
                {
                    letraEncontrada = true;
                    letrasDaPalavraJaUsadas[x] = true;
                    break;
                }
            }

            if (letraEncontrada)
                cores[i] = ConsoleColor.DarkYellow;
            else
                cores[i] = ConsoleColor.DarkRed;
        }

        return cores;
    }
    

    
}
