using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Interface
{
    public class PacoteExpress : IPacote
    {
        public decimal CalcularFrete( decimal peso)
        {

            if (peso > 30 )
            {
                throw new ArgumentException("Peso execede o maximo do modelo Express");
            }

            return 25 + 5 * peso;
        }
    }
}
