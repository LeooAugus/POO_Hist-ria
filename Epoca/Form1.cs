using System;
using System.Drawing;
using System.Windows.Forms;

namespace Epoca
{
    public partial class Form1 : Form // Herança
    {
        Button btn1929 = new Button();
        Button btn1934 = new Button();
        Button btn1937 = new Button();
        Button btn1945 = new Button();
        Button btnCurioso = new Button();

        Label lblTitulo = new Label();
        Label lblConteudo = new Label();

        PictureBox pb = new PictureBox();

        public Form1()
        {
            InitializeComponent();
            construtor();
        }

        public void construtor() // Construtor para configuração 
        {
            // Textos
            btn1929.Text = "1929";
            btn1934.Text = "1934";
            btn1937.Text = "1937";
            btn1945.Text = "1945";
            btnCurioso.Text = "Extras";

            lblTitulo.Text = "Selecione uma das épocas";
            lblConteudo.Text = "Veja o que aconteceu nesses anos específicos";

            // Eventos
            btn1929.Click += Clickado;
            btn1934.Click += Clickado;
            btn1937.Click += Clickado;
            btn1945.Click += Clickado;
            btnCurioso.Click += Clickado;

            // Tamanho do formulário
            this.Size = new Size(900, 400);

            // Tamanho dos botões
            btn1929.Size = new Size(100, 30);
            btn1934.Size = new Size(100, 30);
            btn1937.Size = new Size(100, 30);
            btn1945.Size = new Size(100, 30);
            btnCurioso.Size = new Size(100, 30);

            lblTitulo.AutoSize = true;

            lblConteudo.AutoSize = false;
            lblConteudo.Size = new Size(500, 200);

            pb.Size = new Size(260 , 200);

            // Localização
            btn1929.Location = new Point(100, 50);
            btn1934.Location = new Point(240, 50);
            btn1937.Location = new Point(380, 50);
            btn1945.Location = new Point(520, 50);
            btnCurioso.Location = new Point(660, 50);

            lblTitulo.Location = new Point(50, 110);
            lblConteudo.Location = new Point(50, 150);

            pb.Location = new Point(550, 150);

            // Pb
            pb.SizeMode = PictureBoxSizeMode.StretchImage;
            pb.Image = Image.FromFile(@"C:\Users\leona\source\repos\Historia\Epoca\Img\Historia.png");

            // Adicionando controles
            this.Controls.Add(btn1929);
            this.Controls.Add(btn1934);
            this.Controls.Add(btn1937);
            this.Controls.Add(btn1945);
            this.Controls.Add(btnCurioso);

            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblConteudo);

            this.Controls.Add(pb);
        }

        private void Clickado(object sender, EventArgs e)
        {
            Button botao = (Button)sender;

            // POLIMORFISMO
            EpocaHistorica epoca = null;

            if (botao == btn1929)
            {
                epoca = new Epoca1929();
                pb.Image = Image.FromFile(@"C:\Users\leona\source\repos\Historia\Epoca\Img\Crise1929.jpg");
            }
            else if (botao == btn1934)
            {
                epoca = new Epoca1934();
                pb.Image = Image.FromFile(@"C:\Users\leona\source\repos\Historia\Epoca\Img\GovProvisorio.jpg");
            }
            else if (botao == btn1937)
            {
                epoca = new Epoca1937();
                pb.Image = Image.FromFile(@"C:\Users\leona\source\repos\Historia\Epoca\Img\GovConstitucional.jpg");
            }
            else if (botao == btn1945)
            {
                epoca = new Epoca1945();
                pb.Image = Image.FromFile(@"C:\Users\leona\source\repos\Historia\Epoca\Img\EstadoNovo.jpg");

            }
            else if (botao == btnCurioso)
            {
                epoca = new Curiosidades();
                pb.Image = Image.FromFile(@"C:\Users\leona\source\repos\Historia\Epoca\Img\Curiosidades.png");
            }

            // Exibindo as informações
            lblConteudo.Text = epoca.MostrarInformacoes();
        }
    }
}