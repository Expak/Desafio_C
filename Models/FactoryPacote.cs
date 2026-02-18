using Models.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class FactoryPacote
    {
        public static IPacote Build(TipoService tipoService)
        {          

            return tipoService switch
            {
                TipoService.Standard => new PacoteStandard(),
                TipoService.Express => new PacoteExpress(),
                _ => throw new ArgumentException("Tipo inválido")
            };
        }
    }
}
