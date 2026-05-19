using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Epoca
{
    public class Epoca1929 : EpocaHistorica
    {
        public Epoca1929() : base(
                  "Crise de 1929",
                  "A grande queda na bolsa de valores de Nova York em 1929, conhecida como a Crise de 1929 ou a Grande Depressão, teve um impacto devastador na economia global. O colapso do mercado acionário levou a uma onda de falências, desemprego em massa e uma profunda recessão econômica que durou por toda a década de 1930. A crise começou com a especulação desenfreada no mercado de ações, seguida por uma série de eventos que culminaram no crash de outubro de 1929. O impacto da crise foi sentido em todo o mundo, afetando países industrializados e em desenvolvimento, e levou a mudanças significativas nas políticas econômicas e financeiras globais."
            )
        {
        }

        public override string MostrarInformacoes()
        {
            return "1929 - " + base.MostrarInformacoes();
        }
    }

}

