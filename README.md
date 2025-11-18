# Projeto ControleContas (C#)

Este projeto contém a implementação em **C# (C Sharp)** do diagrama de classes UML "Projeto ControleContas", conforme solicitado no exercício.

## Diagrama de Classes Implementado

O diagrama define as seguintes classes e suas relações:

- **`Cliente`**: Contém informações do cliente e validações de maioridade (18 anos) e CPF (11 dígitos).
- **`Conta` (Abstrata)**: Classe base para todos os tipos de conta. Implementa as regras de número de conta (> 999), saldo inicial padrão (R$ 10,00) e os métodos `Depositar` e `Transferir`. O método `Sacar` é abstrato.
- **`ContaCorrente`**: Estende `Conta`. Implementa o método `Sacar` com a regra de desconto de R$ 0,10 por saque.
- **`ContaPoupanca`**: Estende `Conta`. Adiciona atributos para rendimento e implementa o método `Sacar` com a regra de desconto de R$ 0,10 por saque.
- **`ContaEspecial`**: Estende `Conta`. Adiciona o atributo `Limite` e implementa o método `Sacar` considerando o limite e o desconto de R$ 0,10.
- **`Agencia`**: Gerencia uma lista de objetos `Conta`. Implementa os métodos `InserirConta` e `CalcularTotal` (soma de todos os saldos).

## Estrutura do Projeto

O código está estruturado em arquivos C# simples, prontos para serem compilados e executados em um ambiente .NET.

```
ControleContasCS/
├── Agencia.cs
├── Cliente.cs
├── Conta.cs
├── ContaCorrente.cs
├── ContaEspecial.cs
├── ContaPoupanca.cs
├── Program.cs
└── README.md
```

## Como Executar

Para executar este projeto, você precisará do .NET SDK instalado.

1. **Navegue até o diretório do projeto:**
   ```bash
   cd ControleContasCS
   ```

2. **Crie um projeto de console (se necessário) e adicione os arquivos:**
   (Para simplificar, os arquivos estão prontos para serem usados em um projeto de console .NET)

3. **Compile e Execute (usando `dotnet run`):**
   ```bash
   dotnet new console -n ControleContasCSProject
   # Copie os arquivos .cs para a pasta do projeto
   dotnet run
   ```

O arquivo `Program.cs` contém um exemplo de uso de todas as classes e demonstra a aplicação das regras de negócio.
