using System;

namespace ControleContasCS
{
    public class ContaCorrente : Conta
    {
        // Construtores
        public ContaCorrente(Cliente titular, long numero) : base(titular, numero) { }
        public ContaCorrente(Cliente titular, long numero, decimal saldoInicial) : base(titular, numero, saldoInicial) { }

        // Implementação do método Sacar
        public override bool Sacar(decimal valor)
        {
            // Regra: A cada saque deve ser descontado o valor de R$0,10
            const decimal taxaSaque = 0.10m;
            decimal valorTotal = valor + taxaSaque;

            if (valorTotal <= this.Saldo)
            {
                this.Saldo -= valorTotal;
                return true;
            }
            return false;
        }
    }
}
