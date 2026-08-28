using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Dia_07._08
{
    public class Operacao
    {
        public string Tipo { get; set; }
        public double Valor { get; set; }
        public DateTime Data { get; set; }

        public Operacao(string tipo, double valor)
        {
            Tipo = tipo;
            Valor = valor;
            Data = DateTime.Now;
        }
    }
}
