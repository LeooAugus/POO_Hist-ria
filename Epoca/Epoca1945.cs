using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Epoca
{
    public class Epoca1945 : EpocaHistorica
    {
        public Epoca1945()
            : base(
                  "1945",
                  "Em 1945, o mundo testemunhou o fim da Segunda Guerra Mundial, um dos conflitos mais devastadores da história. A guerra terminou com a rendição incondicional da Alemanha em maio e do Japão em setembro, após os bombardeios atômicos de Hiroshima e Nagasaki. O ano de 1945 também marcou o início da Guerra Fria entre os Estados Unidos e a União Soviética, que se tornaram as superpotências globais emergentes. No Brasil, 1945 foi um ano de transição política, com o fim do Estado Novo e a redemocratização do país, culminando na eleição de Eurico Gaspar Dutra como presidente."
                  )
        {
        }

        public override string MostrarInformacoes()
        {
            return "1945 - " + base.MostrarInformacoes();
        }
    }
}
