using System.Collections.Generic;
using System.Linq;

namespace ControleContasCS
{
    public class Agencia
    {
        private List<Conta> contas;

        public Agencia()
        {
            this.contas = new List<Conta>();
        }

        // Método InserirConta(conta: Conta): void
        // Regra: InserirConta controla o total de contas cadastradas
        public void InserirConta(Conta conta)
        {
            this.contas.Add(conta);
        }

        // Método CalcularTotal(): double
        // Regra: CalcularTotal retorna o valor total da soma de todos os saldos
        public decimal CalcularTotal()
        {
            return contas.Sum(c => c.Saldo);
        }

        // Getter para a lista de contas (opcional, para testes)
        public IReadOnlyList<Conta> Contas => contas.AsReadOnly();
    }
}
