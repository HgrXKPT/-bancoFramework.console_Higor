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
        private decimal _saldo;

        public Cliente() { }
        public decimal Saldo
        {
            get => _saldo;
            set
            {
                
                _saldo = value;
            }
        }

    }
}