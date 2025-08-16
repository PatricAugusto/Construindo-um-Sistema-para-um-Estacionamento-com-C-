using System;
using System.Collections.Generic;
using System.Linq;

namespace Estacionamento
{
    public class Estacionamento
    {
        private readonly int capacidade;
        private readonly List<Veiculo> veiculosEstacionados;

        public Estacionamento(int capacidadeTotal)
        {
            if (capacidadeTotal <= 0)
            {
                throw new ArgumentException("A capacidade do estacionamento deve ser um número positivo.");
            }

            this.capacidade = capacidadeTotal;
            this.veiculosEstacionados = new List<Veiculo>();
        }

        public bool EstacionarVeiculo(Veiculo veiculo)
        {
            if (veiculosEstacionados.Count >= capacidade)
            {
                Console.WriteLine("Desculpe, o estacionamento está lotado.");
                return false;
            }

            if (veiculosEstacionados.Any(v => v.Placa == veiculo.Placa))
            {
                Console.WriteLine($"Veículo com placa {veiculo.Placa} já está estacionado.");
                return false;
            }

            veiculosEstacionados.Add(veiculo);
            Console.WriteLine($"Veículo com placa {veiculo.Placa} estacionado com sucesso!");
            return true;
        }

        public double RetirarVeiculo(string placa, double valorHora)
        {
            var veiculoParaRemover = veiculosEstacionados.FirstOrDefault(v => v.Placa == placa);

            if (veiculoParaRemover == null)
            {
                Console.WriteLine($"Veículo com placa {placa} não encontrado.");
                return 0;
            }

            veiculosEstacionados.Remove(veiculoParaRemover);

            TimeSpan tempoEstacionado = DateTime.Now - veiculoParaRemover.HoraEntrada;
            int horas = (int)Math.Ceiling(tempoEstacionado.TotalHours);
            double valorTotal = horas * valorHora;

            Console.WriteLine($"Veículo com placa {placa} removido. Tempo: {horas} hora(s). Valor a pagar: R$ {valorTotal:F2}");
            return valorTotal;
        }

        public void ExibirVagas()
        {
            int vagasOcupadas = veiculosEstacionados.Count;
            int vagasDisponiveis = capacidade - vagasOcupadas;

            Console.WriteLine($"--- Status do Estacionamento ---");
            Console.WriteLine($"Capacidade total: {capacidade}");
            Console.WriteLine($"Vagas ocupadas: {vagasOcupadas}");
            Console.WriteLine($"Vagas disponíveis: {vagasDisponiveis}");
            Console.WriteLine("----------------------------------");
        }
    }
}