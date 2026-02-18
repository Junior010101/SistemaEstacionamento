// <copyright file="Program.cs" company="Junior010101">
// Copyright (c) Junior010101. All rights reserved.
// </copyright>
// See https://aka.ms/new-console-template for more information
using SistemaEstacionamento.Models;

Estacionamento estacionamento = new();

float precoInicial;
float precoHora;
bool entradaValida;

Console.WriteLine("Seja bem-vindo ao sistema de estacionamento!");

do
{
    Console.Write("Digite o preço inicial: ");

    entradaValida = float.TryParse(Console.ReadLine(), out precoInicial);

    if (!entradaValida)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Erro: Esse valor não é válido.");
        Console.ResetColor();

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey(intercept: true);
        Console.Clear();
    }
}
while (!entradaValida);

do
{
    Console.Write("\nAgora digite o preço por hora: ");

    entradaValida = float.TryParse(Console.ReadLine(), out precoHora);

    if (!entradaValida)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Erro: Esse valor não é válido.");
        Console.ResetColor();

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey(intercept: true);
        Console.Clear();
    }
}
while (!entradaValida);

Console.Clear();

while (true)
{
    Console.WriteLine("""
    /////////////| Sistema de Estacionamento |/////////////
    
    (1) - Cadastrar veículo
    (2) - Remover veículo
    (3) - Listar veículos
    (4) - Encerrar
    """);

    Console.Write("\nDigite a sua opção: ");

    string opcao = Console.ReadLine() ?? string.Empty;
    string? placa;

    switch (opcao)
    {
        case "1":
            Console.WriteLine("\nDigite a placa do veículo para estacionar:");
            Console.Write(">: ");

            placa = Console.ReadLine();

            if (string.IsNullOrEmpty(placa))
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Erro: Entrada vazia ou nula.\n");
                Console.ResetColor();
            }
            else
            {
                var (deuCerto, mensagem) = estacionamento.CadastrarVeiculo(placa);

                Console.Clear();
                Console.ForegroundColor = deuCerto ? ConsoleColor.Green : ConsoleColor.Red;
                Console.WriteLine(mensagem + "\n");
                Console.ResetColor();
            }

            break;

        case "2":
            Console.WriteLine("\nDigite a placa do veículo para remover:");
            Console.Write(">: ");

            placa = Console.ReadLine();

            if (string.IsNullOrEmpty(placa))
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Erro: Entrada vazia ou nula.\n");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("\nDigite a quantidade de horas que o veículo permaneceu estacionado:");
                Console.Write(">: ");

                if (float.TryParse(Console.ReadLine(), out float horas))
                {
                    var (deuCerto, mensagem) = estacionamento.RemoverVeiculo(
                        placa,
                        precoInicial,
                        precoHora,
                        horas);

                    Console.Clear();
                    Console.ForegroundColor = deuCerto ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.WriteLine(mensagem + "\n");
                    Console.ResetColor();
                }
                else
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Erro: Esse valor não é válido.");
                    Console.ResetColor();
                }
            }

            break;

        case "3":
            estacionamento.ListarVeiculos();
            break;

        case "4":
            Console.Clear();
            return;

        default:
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Opção Invalida.\n");
            Console.ResetColor();
            break;
    }
}
