using System;
using System.Collections.Generic;
using System.Text;

namespace Models.Interface
{
    public class PacoteStandard : IPacote
    {
        public decimal CalcularFrete(decimal peso)
        {
            return 10 + 2 * peso;
        }
    }
}
