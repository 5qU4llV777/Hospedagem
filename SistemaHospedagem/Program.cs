using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SISTEMA DE RESERVAS ===");
        
        // Criando hóspedes
        var hospede1 = new Pessoa("João Silva", 35);
        var hospede2 = new Pessoa("Maria Silva", 32);
        var hospede3 = new Pessoa("Pedro Silva", 8);
        
        // Criando suítes
        var suiteLuxo = new Suite("Luxo", 4, 250.00m);
        var suiteStandard = new Suite("Standard", 2, 150.00m);
        
        // Criando lista de hóspedes
        var hospedes = new List<Pessoa> { hospede1, hospede2, hospede3 };
        
        // Criando reserva
        var reserva = new Reserva(hospedes, suiteLuxo, 12); // 12 dias com desconto
        
        // Exibindo informações
        Console.WriteLine($"Hóspedes:");
        foreach (var hospede in reserva.Hospedes)
        {
            Console.WriteLine($"  - {hospede}");
        }
        
        Console.WriteLine($"Suíte: {reserva.Suite}");
        Console.WriteLine($"Dias: {reserva.Dias}");
        Console.WriteLine($"Quantidade de hóspedes: {reserva.ObterQuantidadeHospedes()}");
        Console.WriteLine($"Valor total: R$ {reserva.CalcularValorDiaria():F2}");
        Console.WriteLine($"Capacidade adequada: {reserva.VerificarCapacidade()}");
        
        // Testando com capacidade insuficiente
        Console.WriteLine("\n=== TESTE DE CAPACIDADE ===");
        var reservaErro = new Reserva(hospedes, suiteStandard, 5); // 3 pessoas em suíte para 2
        Console.WriteLine(reservaErro.ToString());
        
        Console.WriteLine("\nPressione qualquer tecla para sair...");
        Console.ReadKey();
    }
}