using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Epoca
{
    public class Curiosidades : EpocaHistorica
    {
        public Curiosidades()
            : base(
                  "Curiosidades",
                  "Durante a década de 1930, o Brasil enfrentou uma série de desafios econômicos e políticos que moldaram a história do país. Aqui estão algumas curiosidades sobre esse período:\r\n" +
                  "1. A Crise de 1929, também conhecida como a Grande Depressão, teve um impacto significativo no Brasil, levando a uma queda nas exportações e ao aumento do desemprego.\r\n" +
                  "2. Getúlio Vargas chegou ao poder em 1930 após liderar uma revolução que depôs o presidente Washington Luís. Ele governou o país por mais de 15 anos, implementando uma série de reformas sociais e econômicas.\r\n" +
                  "3. Durante o governo de Vargas, o Brasil passou por um processo de industrialização acelerada, com a criação de empresas estatais como a Companhia Siderúrgica Nacional (CSN) e a Petrobras.\r\n" +
                  "4. O Estado Novo, instaurado por Vargas em 1937, foi um regime autoritário que durou até 1945. Durante esse período, houve censura à imprensa e perseguição a opositores políticos.\r\n" +
                  "5. O Brasil participou da Segunda Guerra Mundial ao lado dos Aliados, enviando tropas para combater na Itália. Essa participação ajudou a fortalecer as relações internacionais do país.")
        {
        }
        public override string MostrarInformacoes()
        {
            return "Curiosidades - " + base.MostrarInformacoes();
        }
    }
}
