namespace menu_principal
{
    // Herencia: este formulario hereda de la clase Form de Windows Forms.
    public partial class Form1 : Form
    {
        // Menú principal desde el que se accede a la gestión de prendas y outfits.
        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            // Objeto: se crea el botón Inicio durante la ejecución.
            var btnInicio = new Button
            {
                Name = "btnInicio",
                Text = "Inicio",
                Location = new Point(700, 12),
                Size = new Size(75, 28),
                ForeColor = Color.SteelBlue,
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnInicio.Click += btnInicio_Click;
            Controls.Add(btnInicio);
            btnInicio.BringToFront();

            Activated += Form1_Activated;
            btnPrendas.Click += btnPrendas_Click;
            btnCrearOutfit.Click += btnCrearOutfit_Click;
            button1.Click += button1_Click;
            btnOutfitHoy.Click += btnOutfitHoy_Click;
            ActualizarResumen();
        }

        private void btnInicio_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void Form1_Activated(object? sender, EventArgs e)
        {
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            var cantidadPrendas = AppState.Prendas.Count;
            var cantidadOutfits = AppState.Outfits.Count;

            ñbñnuprendas.Text = $"{cantidadPrendas} {(cantidadPrendas == 1 ? "prenda" : "prendas")}";
            lblnuoutfit.Text = $"{cantidadOutfits} {(cantidadOutfits == 1 ? "outfit" : "outfits")}";
            lblOutfitHoy.Text = cantidadOutfits == 0
                ? "Aún no tienes outfits guardados."
                : cantidadOutfits == 1
                    ? "Tienes un outfit guardado."
                    : $"Tienes {cantidadOutfits} outfits guardados.";
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (AppState.Outfits.Count == 0)
            {
                MessageBox.Show("Aún no tienes outfits guardados.");
                return;
            }

            using var vistaOutfits = new OutfitPreviewForm(AppState.Outfits, "Mis outfits");
            vistaOutfits.ShowDialog(this);
        }

        private void btnOutfitHoy_Click(object? sender, EventArgs e)
        {
            var outfit = AppState.OutfitDeHoy;
            if (outfit is null)
            {
                MessageBox.Show("Aún no tienes un outfit guardado para hoy.");
                return;
            }

            using var vistaOutfit = new OutfitPreviewForm(new[] { outfit }, "Outfit de hoy");
            vistaOutfit.ShowDialog(this);
        }

        private void btnPrendas_Click(object? sender, EventArgs e)
        {
            var prendas = new Prendas.Form1();
            prendas.FormClosed += (_, _) => Show();

            Hide();
            prendas.Show();
        }

        private void btnCrearOutfit_Click(object? sender, EventArgs e)
        {
            var crearOutfit = new Crear_outfit.Form1();
            crearOutfit.FormClosed += (_, _) => Show();

            Hide();
            crearOutfit.Show();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
