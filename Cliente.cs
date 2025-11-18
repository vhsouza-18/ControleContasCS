using System;
using System.Linq;

namespace ControleContasCS
{
    public class Cliente
    {
        public string Email { get; set; }
        public int AnoNascimento { get; private set; }
        public string Nome { get; private set; }
        public string Cpf { get; private set; }

        // Construtor
        public Cliente(string nome, int anoNascimento, string cpf)
        {
            // Validação de idade (maior de 18 anos)
            int anoAtual = DateTime.Now.Year;
            if (anoAtual - anoNascimento < 18)
            {
                throw new ArgumentException("O cliente deve ser maior de 18 anos.");
            }
            this.AnoNascimento = anoNascimento;

            // Validação de CPF (11 dígitos)
            if (string.IsNullOrEmpty(cpf) || cpf.Length != 11 || !cpf.All(char.IsDigit))
            {
                throw new ArgumentException("O CPF deve ter 11 dígitos numéricos.");
            }
            this.Cpf = cpf;

            this.Nome = nome;
        }
    }
}
