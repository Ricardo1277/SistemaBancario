using System;

namespace SistemaBancario
{
    class Program
    {
        static void Main(string[] args)
        {
            ContaCorrente minhaConta = new ContaCorrente("Ricardo Feitosa", 1000.00m);

            Console.WriteLine($"Bem-vindo, {minhaConta.Titular}!");

            // O laço WHILE fará o código repetir
            while (minhaConta.Saldo > 0)
            {
                Console.WriteLine("\n------------------------------------------");
                Console.WriteLine($"Saldo disponível: {minhaConta.Saldo:C}");
                Console.Write("Digite o valor do saque (ou '0' para sair): ");
                
                string entrada = Console.ReadLine();

                if (decimal.TryParse(entrada, out decimal valorSaque))
                {
                    if (valorSaque == 0) break; // Sai do loop se digitar 0

                    minhaConta.Sacar(valorSaque);
                }
                else
                {
                    Console.WriteLine("Erro: Valor inválido. Digite apenas números.");
                }
            }

            if (minhaConta.Saldo <= 0)
            {
                Console.WriteLine("\nSua conta está sem saldo. O programa será encerrado.");
            }

            Console.WriteLine("Obrigado por utilizar nosso sistema!");
            Console.ReadKey();
        }
    }

    public class ContaCorrente
    {
        public string Titular { get; set; }
        public decimal Saldo { get; private set; }

        public ContaCorrente(string titular, decimal saldoInicial)
        {
            Titular = titular;
            Saldo = saldoInicial;
        }

        public void Sacar(decimal valor)
        {
            if (valor <= 0)
            {
                Console.WriteLine("Erro: O valor deve ser maior que zero.");
            }
            else if (valor > Saldo)
            {
                Console.WriteLine($"SAQUE NEGADO! Saldo insuficiente ({Saldo:C}).");
            }
            else
            {
                Saldo -= valor;
                Console.WriteLine($"SUCESSO: Saque de {valor:C} realizado.");
            }
        }
    }
}