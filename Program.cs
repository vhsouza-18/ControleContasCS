using System;

namespace ControleContasCS
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Projeto ControleContas (C#) ---");

            // 1. Criação de Clientes
            Cliente cliente1 = null;
            Cliente cliente2 = null;
            try
            {
                // Cliente maior de 18 anos e CPF de 11 dígitos
                cliente1 = new Cliente("João Silva", 1990, "12345678901");
                cliente1.Email = "joao.silva@email.com";
                Console.WriteLine($"\nCliente 1 criado: {cliente1.Nome}");

                // Cliente 2
                cliente2 = new Cliente("Maria Souza", 2000, "98765432109");
                Console.WriteLine($"Cliente 2 criado: {cliente2.Nome}");

                // Tentativa de criar cliente menor de 18 anos (deve falhar)
                // Cliente clienteMenor = new Cliente("Pedro", 2020, "11122233344");

            }
            catch (ArgumentException e)
            {
                Console.Error.WriteLine($"Erro ao criar cliente: {e.Message}");
            }

            // 2. Criação de Contas
            Agencia agencia = new Agencia();
            ContaCorrente cc = null;
            ContaPoupanca cp = null;
            ContaEspecial ce = null;

            if (cliente1 != null && cliente2 != null)
            {
                try
                {
                    // Conta Corrente (saldo inicial padrão R$ 10,00)
                    cc = new ContaCorrente(cliente1, 1001);
                    agencia.InserirConta(cc);
                    Console.WriteLine($"\nConta Corrente (CC) criada para {cliente1.Nome}. Saldo: R${cc.Saldo:F2}");

                    // Conta Poupança (com saldo inicial)
                    cp = new ContaPoupanca(cliente2, 2002, 500.00m, 0.05f, 15);
                    agencia.InserirConta(cp);
                    Console.WriteLine($"Conta Poupança (CP) criada para {cliente2.Nome}. Saldo: R${cp.Saldo:F2}");

                    // Conta Especial (com limite)
                    ce = new ContaEspecial(cliente1, 3003, 1000.00m);
                    agencia.InserirConta(ce);
                    Console.WriteLine($"Conta Especial (CE) criada para {cliente1.Nome}. Saldo: R${ce.Saldo:F2}, Limite: R${ce.Limite:F2}");

                    // Tentativa de criar conta com número <= 999 (deve falhar)
                    // ContaCorrente ccInvalida = new ContaCorrente(cliente1, 999);

                }
                catch (ArgumentException e)
                {
                    Console.Error.WriteLine($"Erro ao criar conta: {e.Message}");
                }
            }

            // 3. Operações
            if (cc != null && cp != null && ce != null)
            {
                // Depósito
                cc.Depositar(100.00m);
                Console.WriteLine($"\nDepósito de R$ 100,00 na CC. Novo Saldo: R${cc.Saldo:F2}");

                // Saque na Conta Corrente (desconta R$ 0,10)
                bool saqueCC = cc.Sacar(50.00m);
                Console.WriteLine($"Saque de R$ 50,00 na CC. Sucesso: {saqueCC}. Novo Saldo: R${cc.Saldo:F2}");

                // Transferência
                bool transferencia = cc.Transferir(cp, 10.00m);
                Console.WriteLine($"Transferência de R$ 10,00 da CC para CP. Sucesso: {transferencia}");
                Console.WriteLine($"Saldo CC: R${cc.Saldo:F2}. Saldo CP: R${cp.Saldo:F2}");

                // Saque na Conta Especial (considera limite)
                decimal valorSaqueCE = 1000.00m;
                bool saqueCE = ce.Sacar(valorSaqueCE);
                Console.WriteLine($"Saque de R$ {valorSaqueCE:F2} na CE. Sucesso: {saqueCE}. Novo Saldo: R${ce.Saldo:F2}");

                // Saque que ultrapassa o limite (deve falhar)
                decimal valorSaqueFalha = 1001.00m;
                bool saqueCEFalha = ce.Sacar(valorSaqueFalha);
                Console.WriteLine($"Saque de R$ {valorSaqueFalha:F2} na CE. Sucesso: {saqueCEFalha}. Saldo: R${ce.Saldo:F2}");

                // Rendimento da Poupança
                cp.CalcularRendimento();
                Console.WriteLine($"Rendimento da CP calculado. Novo Saldo: R${cp.Saldo:F2}");

                // 4. Cálculo Total da Agência
                decimal totalAgencia = agencia.CalcularTotal();
                Console.WriteLine($"\nTotal de saldos na Agência: R${totalAgencia:F2}");
            }
        }
    }
}
