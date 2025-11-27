using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Interface;

namespace Domain.Model
{
    public class Cliente : Pessoa
    {
        private float _saldo;

        private readonly ICalculo _calculo;
        public Cliente(ICalculo calc)
        {
            _calculo = calc;
        }
        public float Saldo
        {
            get => _saldo;
            set
            {
                
                _saldo = value;
            }
        }

        public void Depositar(float valor)
           
        {
        
            Saldo = _calculo.Soma(this.Saldo, valor);
        }

    

        public void Sacar(float valor)
        {
            Saldo = _calculo.Subtracao(this.Saldo, valor);
        }
    }
}