using System;
using System.Text.RegularExpressions;

class ValidadorCartaoCredito
{
    static void Main()
    {
        Console.WriteLine("=== Validador de Bandeiras de Cartão de Crédito ===\n");
        
        while (true)
        {
            Console.Write("Digite o número do cartão (ou 'sair' para encerrar): ");
            string entrada = Console.ReadLine();
            
            if (entrada.ToLower() == "sair")
                break;
                
            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("❌ Entrada inválida. Digite um número de cartão.\n");
                continue;
            }
            
            // Remove espaços e hífens
            string numeroCartao = Regex.Replace(entrada, @"[\s-]", "");
            
            if (!Regex.IsMatch(numeroCartao, @"^\d+$"))
            {
                Console.WriteLine("❌ O número deve conter apenas dígitos.\n");
                continue;
            }
            
            string bandeira = ValidarBandeira(numeroCartao);
            
            if (bandeira == "Desconhecida")
            {
                Console.WriteLine($"❌ Bandeira não reconhecida.\n");
            }
            else
            {
                bool luhnValido = ValidarLuhn(numeroCartao);
                Console.WriteLine($"✓ Bandeira: {bandeira}");
                Console.WriteLine($"✓ Dígito verificador (Luhn): {(luhnValido ? "Válido" : "Inválido")}\n");
            }
        }
    }
    
    /// <summary>
    /// Valida e identifica a bandeira do cartão de crédito
    /// </summary>
    static string ValidarBandeira(string numero)
    {
        if (string.IsNullOrEmpty(numero) || numero.Length < 2)
            return "Desconhecida";
        
        // Visa: Começa sempre com o número 4
        if (numero.StartsWith("4"))
            return "Visa";
        
        // American Express: Inicia com 34 ou 37
        if (numero.StartsWith("34") || numero.StartsWith("37"))
            return "American Express";
        
        // Discover: Começa com 6011, 65, ou com a faixa de 644 a 649
        if (numero.StartsWith("6011") || 
            numero.StartsWith("65") || 
            (numero.StartsWith("64") && numero.Length >= 3 && 
             int.Parse(numero.Substring(2, 1)) >= 4 && int.Parse(numero.Substring(2, 1)) <= 9))
            return "Discover";
        
        // Hipercard: Geralmente começa com 6062
        if (numero.StartsWith("6062"))
            return "Hipercard";
        
        // MasterCard: Começa com dígitos entre 51 e 55, ou entre 2221 a 2720
        if (numero.Length >= 2)
        {
            if ((numero.StartsWith("51") || numero.StartsWith("52") || 
                 numero.StartsWith("53") || numero.StartsWith("54") || 
                 numero.StartsWith("55")))
                return "MasterCard";
            
            if (numero.Length >= 4)
            {
                int primeirosQuatro = int.Parse(numero.Substring(0, 4));
                if (primeirosQuatro >= 2221 && primeirosQuatro <= 2720)
                    return "MasterCard";
            }
        }
        
        // Elo: Pode começar com vários intervalos (4011, 4312, 4389, entre outros)
        if (numero.Length >= 4)
        {
            int primeirosQuatro = int.Parse(numero.Substring(0, 4));
            int[] prefixosElo = { 4011, 4312, 4389, 4514, 4576, 5041, 5078, 5090, 5067, 6362, 6500 };
            
            foreach (int prefixo in prefixosElo)
            {
                if (primeirosQuatro == prefixo)
                    return "Elo";
            }
            
            // Verificar intervalo 627165 a 627634 (Elo)
            if (numero.Length >= 6)
            {
                int primeirosSeisDigitos = int.Parse(numero.Substring(0, 6));
                if (primeirosSeisDigitos >= 627165 && primeirosSeisDigitos <= 627634)
                    return "Elo";
            }
        }
        
        return "Desconhecida";
    }
    
    /// <summary>
    /// Valida o número do cartão usando o algoritmo de Luhn
    /// </summary>
    static bool ValidarLuhn(string numero)
    {
        if (string.IsNullOrEmpty(numero) || numero.Length < 13 || numero.Length > 19)
            return false;
        
        int soma = 0;
        bool ehSegundo = false;
        
        for (int i = numero.Length - 1; i >= 0; i--)
        {
            int digito = int.Parse(numero[i].ToString());
            
            if (ehSegundo)
            {
                digito *= 2;
                if (digito > 9)
                    digito -= 9;
            }
            
            soma += digito;
            ehSegundo = !ehSegundo;
        }
        
        return soma % 10 == 0;
    }
}
