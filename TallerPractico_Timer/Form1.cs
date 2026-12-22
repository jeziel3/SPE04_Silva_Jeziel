
using System.Drawing;

namespace TallerPractico_Timer
{
    public partial class Form1 : Form
    {
        private int restante = 10;
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            restante--;
            lblTiempo.Text = restante.ToString();

            if(restante == 0)
            {
                timer1.Stop();
                MessageBox.Show("¡Tiempo!");
            }

            if (restante < 4)
            {
                lblTiempo.ForeColor = Color.Red;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            // Valida que en txtSegundos haya un número entero mayor a 0
            if (int.TryParse(txtSegundos.Text, out int segundos) && segundos > 0)
            {
                restante = segundos;
                lblTiempo.Text = restante.ToString();
                lblTiempo.ForeColor = Color.Green; // Vuelve al color normal
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Ingresa un número entero mayor a 0.");
            }
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            restante = 10;
            txtSegundos.Text = "10";
            txtSegundos.Text = restante.ToString();
            lblTiempo.ForeColor = Color.Green;
        }
    }
}
