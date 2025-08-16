using System;

namespace Estacionamento
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int capacidadeEstacionamento;
            double valorPorHora;

            Console.WriteLine("Bem-vindo ao sistema de estacionamento!");
            Console.Write("Digite a capacidade máxima do estacionamento: ");
            while (!int.TryParse(Console.ReadLine(), out capacidadeEstacionamento) || capacidadeEstacionamento <= 0)
            {
                Console.WriteLine("Valor inválido. Por favor, digite um número inteiro positivo.");
                Console.Write("Digite a capacidade máxima do estacionamento: ");
            }

            Console.Write("Digite o valor por hora: R$ ");
            while (!double.TryParse(Console.ReadLine(), out valorPorHora) || valorPorHora <= 0)
            {
                Console.WriteLine("Valor inválido. Por favor, digite um número positivo.");
                Console.Write("Digite o valor por hora: R$ ");
            }

            Estacionamento estacionamento = new Estacionamento(capacidadeEstacionamento);
            string opcao = string.Empty;

            while (opcao != "4")
            {
                Console.Clear();
                Console.WriteLine("--- Menu do Estacionamento ---");
                Console.WriteLine("1 - Estacionar veículo");
                Console.WriteLine("2 - Retirar veículo");
                Console.WriteLine("3 - Exibir vagas");
                Console.WriteLine("4 - Sair");
                Console.WriteLine("------------------------------");
                Console.Write("Escolha uma opção: ");

                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("Digite a placa do veículo: ");
                        string placaEstacionar = Console.ReadLine().ToUpper();
                        estacionamento.EstacionarVeiculo(new Veiculo(placaEstacionar));
                        break;
                    
                    case "2":
                        Console.Write("Digite a placa do veículo a ser retirado: ");
                        string placaRetirar = Console.ReadLine().ToUpper();
                        estacionamento.RetirarVeiculo(placaRetirar, valorPorHora);
                        break;
                    
                    case "3":
                        estacionamento.ExibirVagas();
                        break;
                    
                    case "4":
                        Console.WriteLine("Encerrando o sistema...");
                        break;
                    
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}