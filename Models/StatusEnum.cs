using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Models
{
    public enum StatusEnum
    {
        [Description("Pendente")]
        Pendente = 1,

        [Description("Em trânsito")]
        EmTransito = 2,

        [Description("Entregue")]
        Entregue = 3
    }
}
