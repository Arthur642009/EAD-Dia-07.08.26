using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dia_07._08
{
    public class CaixaEletronico
    {
        public double Saldo { get; set; } = 1000;

    public Operacao[] Operacoes { get; set; } = new Operacao[100];

    public int QuantidadeOperacoes { get; set; }


    public void Depositar(double valor)
    {
        Saldo = Saldo + valor;

        Operacoes[QuantidadeOperacoes] =
            new Operacao("Depósito", valor);

        QuantidadeOperacoes++;
    }


    public bool Sacar(double valor)
    {
        if(valor <= 0)
        {
            return false;
        }

        if(valor > Saldo)
        {
            return false;
        }

        Saldo = Saldo - valor;

        Operacoes[QuantidadeOperacoes] =
            new Operacao("Saque", valor);

        QuantidadeOperacoes++;

        return true;
    }


    public bool Desfazer()
    {
        if(QuantidadeOperacoes == 0)
        {
            return false;
        }

        Operacao ultimaOperacao =
            Operacoes[QuantidadeOperacoes - 1];

        if(ultimaOperacao.Tipo == "Depósito")
        {
            Saldo = Saldo - ultimaOperacao.Valor;
        }
        else if(ultimaOperacao.Tipo == "Saque")
        {
            Saldo = Saldo + ultimaOperacao.Valor;
        }

        Operacoes[QuantidadeOperacoes - 1] = null!;

        QuantidadeOperacoes--;

        return true;
    }
    }
}