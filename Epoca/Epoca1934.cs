using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Epoca.Form1;

namespace Epoca
{
    public class Epoca1934 : EpocaHistorica
    {
        public Epoca1934() : base(
                  "1934",
                  "Em 1934, o Brasil estava passando por um período de transição política e social. Getúlio Vargas, que havia assumido o poder em 1930, estava consolidando seu governo e implementando uma série de reformas. Durante esse ano, foi promulgada a Constituição de 1934, que estabeleceu um regime democrático e garantiu direitos trabalhistas. No entanto, o país ainda enfrentava desafios econômicos e sociais, com a crise mundial afetando as exportações brasileiras. Além disso, houve tensões políticas entre diferentes grupos, incluindo os comunistas e os integralistas, que buscavam influenciar o rumo do país."
            )
        { 
        }

        public override string MostrarInformacoes()
        {
            return "1934 - " + base.MostrarInformacoes();
        }
    }
}
