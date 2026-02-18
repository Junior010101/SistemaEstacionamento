// <copyright file="Estacionamento.cs" company="Junior010101">
// Copyright (c) Junior010101. All rights reserved.
// </copyright>
namespace SistemaEstacionamento.Models;

public class Estacionamento
{
    private readonly List<string> _veiculos = [];

    /// <summary>
    /// Realiza o cadastro de um veículo no sistema de estacionamento.
    /// </summary>
    /// <param name="placa">A string que representa a placa do veículo a ser cadastrado.</param>
    /// <returns>
    /// Uma tupla contendo:
    /// <list type="bullet">
    /// <item>
    /// <term>Sucesso</term>
    /// <description>Indica se o veículo foi cadastrado corretamente.</description>
    /// </item>
    /// <item>
    /// <term>Mensagem</term>
    /// <description>Texto descritivo sobre o resultado da operação (ex: erro ou confirmação).</description>
    /// </item>
    /// </list>
    /// </returns>
    public (bool Sucesso, string Mensagem) CadastrarVeiculo(string placa)
    {
        if (_veiculos.Contains(placa.ToUpper()))
        {
            return (false, "Erro: Veículo já cadastrado no sistema.");
        }

        _veiculos.Add(placa.ToUpper());

        return (true, "Sucesso: Veículo cadastrado no sistema.");
    }

    public (bool Sucesso, string Mensagem) RemoverVeiculo(
        string placa,
        float precoInicial,
        float precoHora,
        float horas)
    {
        if (_veiculos.Contains(placa.ToUpper()))
        {
            _veiculos.Remove(placa.ToUpper());

            return (true, $"O veículo {placa} foi removido" + $" e o preço total foi de: {precoInicial + (precoHora * horas)}");
        }

        return (false, "Erro: Veículo não cadastrado no sistema.");
    }

    public void ListarVeiculos()
    {
        Console.WriteLine("\nOs veículos estacionados são:");

        foreach (string veiculo in _veiculos)
        {
            Console.WriteLine(veiculo);
        }

        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey(intercept: true);
        Console.Clear();
    }
}
