using System;

namespace ControleContasCS
{
    public class ContaPoupanca : Conta
    {
        public float TaxaRendimento { get; set; }
        public int DiaAniversario { get; set; }
        public decimal RendimentoAcumulado { get; private set; }

        // Construtores
        public ContaPoupanca(Cliente titular, long numero, float taxaRendimento, int diaAniversario) : base(titular, numero)
        {
            this.TaxaRendimento = taxaRendimento;
            this.DiaAniversario = diaAniversario;
            this.RendimentoAcumulado = 0.00m;
        }

        public ContaPoupanca(Cliente titular, long numero, decimal saldoInicial, float taxaRendimento, int diaAniversario) : base(titular, numero, saldoInicial)
        {
            this.TaxaRendimento = taxaRendimento;
            this.DiaAniversario = diaAniversario;
            this.RendimentoAcumulado = 0.00m;
        }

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

        // Método para calcular rendimento (exemplo de lógica)
        public void CalcularRendimento()
        {
            // Lógica simplificada: aplica a taxa ao saldo
            decimal taxa = (decimal)TaxaRendimento;
            decimal rendimento = this.Saldo * taxa;
            this.Saldo += rendimento;
            this.RendimentoAcumulado += rendimento;
        }
    }
}
