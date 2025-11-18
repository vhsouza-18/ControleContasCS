using System;

namespace ControleContasCS
{
    public abstract class Conta
    {
        public long Numero { get; private set; }
        public decimal Saldo { get; protected set; }
        public Cliente Titular { get; private set; }

        // Construtor 1: Conta(titular: Cliente, numero: long)
        public Conta(Cliente titular, long numero) : this(titular, numero, 10.00m) { }

        // Construtor 2: Conta(titular: Cliente, saldo: decimal, numero: long)
        public Conta(Cliente titular, long numero, decimal saldoInicial)
        {
            // Regra: o número da conta deve ser superior a 999
            if (numero <= 999)
            {
                throw new ArgumentException("O número da conta deve ser superior a 999.");
            }
            this.Numero = numero;
            this.Titular = titular;

            // Regra: saldo inicial de R$ 10,00 se não informado ou se for menor que R$ 10,00
            this.Saldo = saldoInicial < 0 ? 10.00m : saldoInicial;
        }

        // Método Sacar(valor: decimal): boolean
        public abstract bool Sacar(decimal valor);

        // Método Depositar(valor: decimal): void
        public void Depositar(decimal valor)
        {
            if (valor > 0)
            {
                this.Saldo += valor;
            }
        }

        // Método Transferir(destino: Conta, valor: decimal): boolean
        public bool Transferir(Conta destino, decimal valor)
        {
            if (this.Sacar(valor))
            {
                destino.Depositar(valor);
                return true;
            }
            return false;
        }
    }
}
