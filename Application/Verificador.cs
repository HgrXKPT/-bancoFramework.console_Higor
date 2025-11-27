using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Interface;
using CpfCnpjLibrary;

namespace Application
{
    public class Verificador : IValidator
    {
        public bool ValidarCpf(string cpf)
        {
            return Cpf.Validar(cpf);
        }

       
    }
}
