class ContaBancaria
{
    public string Titular {get; private set;}
    public double Saldo {get; private set;}

    public ContaBancaria (string titular, double saldo)
    {
        Titular = titular;
        if (saldo >= 0)
        {
            Saldo = saldo;
        }
    }

    public void Depositar(double valor)
    {
        if (valor > 0)
        {
            Saldo += valor;
        }
    }

    public void Sacar (double valor)
    {
        if (valor > 0 && valor <= Saldo)
        {
            Saldo -= valor;
        }
    }

    public void ConsultarSaldo()
    {
        Console.WriteLine($"Saldo: R$ {Saldo:F2}");
    }
}