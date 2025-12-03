using Domain.Interface;

namespace Application
{
    public class Calculo : ICalculo
    {
        public decimal Soma(decimal n1,decimal n2)
        {
            return n1 + n2;
        }

        public decimal Subtracao(decimal n1, decimal n2)
        {
            return n1 - n2;
        }
    }
}