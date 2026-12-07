namespace ProjLeds
{
    public partial class Form1 : Form
    {
        private Leds leds = new Leds();
        private PictureBox[] picLeds;
        private Image imgAceso;
        private Image imgApagado;

        public Form1()
        {
            InitializeComponent();

            picLeds = new PictureBox[] { pictureBox1, pictureBox2, pictureBox3, pictureBox4,
                                         pictureBox5, pictureBox6, pictureBox7, pictureBox8 };

            string pasta = Path.Combine(Application.StartupPath, "Imagens");
            imgAceso = Image.FromFile(Path.Combine(pasta, "led_aceso.png"));
            imgApagado = Image.FromFile(Path.Combine(pasta, "led_apagado.png"));

            AtualizarTela();
        }

        private void Botao_Click(object? sender, EventArgs e)
        {
            Button btn = (Button)sender!;
            int led = int.Parse(btn.Text);

            if (leds.getStatus(led))
                leds.apagar(led);
            else
                leds.acender(led);

            AtualizarTela();
        }

        private void AtualizarTela()
        {
            for (int led = 1; led <= 8; led++)
            {
                if (leds.getStatus(led))
                    picLeds[led - 1].Image = imgAceso;
                else
                    picLeds[led - 1].Image = imgApagado;
            }

            byte valor = leds.getStatus();
            lblByte.Text = "Byte: " + valor;
            lblBits.Text = "Bits: " + Convert.ToString(valor, 2).PadLeft(8, '0');
        }
    }
}