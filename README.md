# Sistema de Estacionamento em C#

Este é um projeto de console application em C# que simula um sistema de gerenciamento de estacionamento. O sistema permite ao usuário realizar operações como estacionar, retirar veículos e visualizar o status das vagas disponíveis.

## Funcionalidades

- **Estacionar Veículo**: Registra a entrada de um veículo no estacionamento, atribuindo a ele a hora de chegada.
- **Retirar Veículo**: Calcula o valor a ser pago com base no tempo de permanência e remove o veículo do sistema.
- **Verificar Vagas**: Exibe a capacidade total do estacionamento, o número de vagas ocupadas e as vagas disponíveis.

## Pré-requisitos

Para executar este projeto, você precisa ter o **[.NET SDK](https://dotnet.microsoft.com/download)** instalado em seu computador.

## Como Executar o Projeto

Siga estes passos simples para rodar o sistema no terminal:

### Passo 1: Organizar a estrutura do projeto

Certifique-se de que a sua pasta de projeto contém os seguintes arquivos:

- `EstacionamentoApp.csproj` (gerado pelo comando `dotnet new console`)
- `Program.cs`
- `Estacionamento.cs`
- `Veiculo.cs`

Todos os arquivos `.cs` devem estar no mesmo diretório que o arquivo `.csproj`.

### Passo 2: Abrir o terminal

Navegue até a pasta do projeto no seu terminal (como o Terminal Integrado do VS Code, o Prompt de Comando ou o PowerShell).

Exemplo de comando para navegar até a pasta:
```bash
cd /caminho/para/a/pasta/do/seu/projeto
```

### Passo 3: Executar o sistema

Com o terminal dentro da pasta correta, use o comando dotnet run. Este comando irá compilar e executar a aplicação.

```bash
dotnet run
```

O programa irá começar no terminal, solicitando a capacidade do estacionamento e o valor da hora. Siga as instruções no menu para interagir com o sistema.

### Estrutura do Código

- **Program.cs**: Lógica principal do programa, responsável por exibir o menu e interagir com o usuário.

- **Estacionamento.cs**: Classe que gerencia a lógica de negócio, como estacionar e retirar veículos, e manter o controle das vagas.

- **Veiculo.cs**: Classe que representa um veículo individual, armazenando sua placa e a hora de entrada.