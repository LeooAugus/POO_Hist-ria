using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Epoca
{
    public class Epoca1937 : EpocaHistorica
    {
        public Epoca1937() : base(
                  "1937",
                  "No Brasil, ocorreu o inicio do Estado Novo, um regime autoritário liderado por Getúlio Vargas que durou de 1937 a 1945. O Estado Novo foi marcado por uma forte centralização do poder, a suspensão das liberdades civis e a repressão a opositores políticos. Vargas implementou uma série de reformas econômicas e sociais, incluindo a criação de leis trabalhistas e a promoção da industrialização. No cenário internacional, 1937 foi um ano de crescente tensão, com o início da Segunda Guerra Sino-Japonesa, que marcou o início do conflito entre a China e o Japão, contribuindo para o clima de instabilidade global que culminaria na Segunda Guerra Mundial."
                  )
        {
        }

        public override string MostrarInformacoes()
        {
            return "1937 - " + base.MostrarInformacoes();
        }
    }
}
