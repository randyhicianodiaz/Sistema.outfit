namespace Generador_de_outfits
{
    // Herencia: Form1 hereda de Form y obtiene el comportamiento de una ventana.
    public partial class Form1 : Form
    {
        // Formulario inicial para seleccionar el género antes de entrar al menú principal.
        // Variable: guarda temporalmente el género seleccionado por el usuario.
        string genero = "";
        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1masculino_Click(object sender, EventArgs e)
        {
            pictureBox1masculino.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2Femenino.BorderStyle = BorderStyle.None;
            genero = "Masculino";
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pictureBox2Femenino.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1masculino.BorderStyle = BorderStyle.None;
            genero = "Femenino";
        }

        private void button1_Click_1(object sender, EventArgs e)
        {


            if (genero == "")
            {
                MessageBox.Show("A cabrón, Seleccione un género.");
                return;
            }

            menu_principal.AppState.GeneroActual = genero;
            // Objeto: se crea una instancia del formulario del menú principal.
            var menuPrincipal = new menu_principal.Form1();
            menuPrincipal.FormClosed += (_, _) => Show();
            Hide();
            menuPrincipal.Show();

        }
    }
}
