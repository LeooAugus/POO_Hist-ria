namespace Epoca
{
    public class EpocaHistorica
    {
        // Encapsulamento
        private string titulo;
        private string descricao;

        // Propriedades públicas
        public string Titulo
        {
            get { return titulo; }
            set { titulo = value; }
        }

        public string Descricao
        {
            get { return descricao; }
            set { descricao = value; }
        }


        // Construtor
        public EpocaHistorica(string titulo, string descricao)
        {
            Titulo = titulo;
            Descricao = descricao;
        }

        // Polimorfismo
        public virtual string MostrarInformacoes()
        {
            return Titulo + "\n\n" + Descricao;
        }
    }
}