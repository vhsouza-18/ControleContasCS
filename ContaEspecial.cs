using System;

namespace ControleContasCS
{
    public class ContaEspecial : Conta
    {
        public decimal Limite { get; set; }

        // Construtores
        public ContaEspecial(Cliente titular, long numero, decimal limite) : base(titular, numero)
        {
            this.Limite = limite;
        }

        public ContaEspecial(Cliente titular, long numero, decimal saldoInicial, decimal limite) : base(titular, numero, saldoInicial)
        {
            this.Limite = limite;
        }

        // Implementação do método Sacar
        public override bool Sacar(decimal valor)
        {
            // Regra: O saque deverá considerar o limite
            // Regra: A cada saque deve ser descontado o valor de R$0,10
            const decimal taxaSaque = 0.10m;
            decimal valorTotal = valor + taxaSaque;

            // Saldo disponível (saldo + limite)
            decimal saldoDisponivel = this.Saldo + this.Limite;

            if (valorTotal <= saldoDisponivel)
            {
                this.Saldo -= valorTotal;
                return true;
            }
            return false;
        }
    }
}
