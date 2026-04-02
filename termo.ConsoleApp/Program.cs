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
        foreach(char letra in texto)
        {
            if(!char.IsLetter(letra))
                return false;
            
        }
        return true;
    }

    
}
