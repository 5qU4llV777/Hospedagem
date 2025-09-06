public class Reserva
{
    public List<Pessoa> Hospedes { get; set; }
    public Suite Suite { get; set; }
    public int Dias { get; set; }

    public Reserva(List<Pessoa> hospedes, Suite suite, int dias)
    {
        Hospedes = hospedes;
        Suite = suite;
        Dias = dias;
    }

    public bool VerificarCapacidade()
    {
        return Hospedes.Count <= Suite.Capacidade;
    }

    public decimal CalcularValorDiaria()
    {
        decimal valorTotal = Suite.ValorDiaria * Dias;
        
        // Aplica desconto de 10% para reservas com mais de 10 dias
        if (Dias > 10)
        {
            valorTotal *= 0.9m; // 10% de desconto
        }
        
        return valorTotal;
    }

    public int ObterQuantidadeHospedes()
    {
        return Hospedes.Count;
    }

    public override string ToString()
    {
        string capacidadeOk = VerificarCapacidade() ? "✓" : "✗";
        return $"Reserva: {ObterQuantidadeHospedes()} hóspedes, {Dias} dias\n" +
               $"Suíte: {Suite}\n" +
               $"Valor total: R$ {CalcularValorDiaria():F2}\n" +
               $"Capacidade adequada: {capacidadeOk}";
    }
}