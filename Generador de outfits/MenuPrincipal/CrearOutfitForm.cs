namespace Crear_outfit
{
    // Formulario principal de la aplicación para crear y guardar un outfit.
    // La palabra partial indica que la clase se divide entre este archivo y Form1.Designer.cs.
    public partial class Form1 : Form


    {
        // Constructor del formulario. Inicializa los componentes visuales creados por el diseñador.
        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            // Se conecta el evento Load con el método que carga las opciones de los controles.
            this.Load += Form1_Load;

            // Eventos: actualizan la imagen cuando cambia la prenda seleccionada.
            cmbCamisa.SelectedIndexChanged += cmbPrenda_SelectedIndexChanged;
            cmbPantalon.SelectedIndexChanged += cmbPrenda_SelectedIndexChanged;
            cmbZapato.SelectedIndexChanged += cmbPrenda_SelectedIndexChanged;
        }

        // Evento que se ejecuta cuando el formulario termina de cargarse.
        // sender y e son variables proporcionadas por el sistema de eventos de Windows Forms.
        private void Form1_Load(object sender, EventArgs e)
        {
            // cmbOcasion es un componente ComboBox encapsulado como campo privado en el diseñador.
            // Items es la colección de opciones que se muestran al usuario.
            cmbOcasion.Items.Add("Casual");
            cmbOcasion.Items.Add("Formal");
            cmbOcasion.Items.Add("Fiesta");
            cmbOcasion.Items.Add("Deporte");

            // cmbClima es otro componente ComboBox encapsulado como campo privado.
            cmbClima.Items.Add("Calor");
            cmbClima.Items.Add("Frío");
            cmbClima.Items.Add("Lluvia");

            // Carga las prendas compartidas antes de seleccionar la prenda actual.
            CargarPrendasDisponibles();

        }

        // Carga cada prenda en el selector que corresponde a su tipo.
        private void CargarPrendasDisponibles()
        {
            cmbCamisa.Items.Clear();
            cmbPantalon.Items.Clear();
            cmbZapato.Items.Clear();

            foreach (var prenda in menu_principal.AppState.Prendas)
            {
                if (menu_principal.AppState.EsTipo(prenda, "Camisa"))
                {
                    cmbCamisa.Items.Add(prenda);
                }
                else if (menu_principal.AppState.EsTipo(prenda, "Pantalón"))
                {
                    cmbPantalon.Items.Add(prenda);
                }
                else if (menu_principal.AppState.EsTipo(prenda, "Zapato") ||
                         menu_principal.AppState.EsTipo(prenda, "Tenis"))
                {
                    cmbZapato.Items.Add(prenda);
                }
            }

            // Selecciona automáticamente la prenda que se eligió en el formulario Prendas.
            var prendaSeleccionada = menu_principal.AppState.PrendaSeleccionada;
            if (prendaSeleccionada != null)
            {
                SeleccionarPrenda(cmbCamisa, prendaSeleccionada);
                SeleccionarPrenda(cmbPantalon, prendaSeleccionada);
                SeleccionarPrenda(cmbZapato, prendaSeleccionada);
            }

            // Imágenes: muestra en los PictureBox las imágenes de las prendas seleccionadas.
            ActualizarImagenesPrendas();
        }

        // Busca la prenda seleccionada dentro del ComboBox correspondiente y la marca.
        private static void SeleccionarPrenda(ComboBox selector, menu_principal.Prenda prendaSeleccionada)
        {
            for (var indice = 0; indice < selector.Items.Count; indice++)
            {
                if (selector.Items[indice] is menu_principal.Prenda prenda &&
                    prenda.Nombre == prendaSeleccionada.Nombre &&
                    prenda.Tipo == prendaSeleccionada.Tipo)
                {
                    selector.SelectedIndex = indice;
                    return;
                }
            }
        }

        // Imágenes: relaciona cada ComboBox con el PictureBox de su tipo de prenda.
        private void cmbPrenda_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarImagenesPrendas();
        }

        // Imágenes: copia la imagen de cada prenda seleccionada al PictureBox correspondiente.
        private void ActualizarImagenesPrendas()
        {
            pictureBoxPrenda1.Image = (cmbCamisa.SelectedItem as menu_principal.Prenda)?.Imagen;
            pictureBoxPrenda2.Image = (cmbPantalon.SelectedItem as menu_principal.Prenda)?.Imagen;
            pictureBoxPrenda3.Image = (cmbZapato.SelectedItem as menu_principal.Prenda)?.Imagen;
        }

        // Evento que se ejecuta cuando cambia el texto del nombre del outfit.
        // Actualmente se conserva vacío para no modificar la funcionalidad existente.
        private void txtNombreOutfit_TextChanged(object sender, EventArgs e)
        {

        }

        // Evento del botón Guardar outfit.
        // btnGuardarOutfit es un componente Button encapsulado como campo privado.
        private void btnGuardarOutfit_Click(object sender, EventArgs e)
        {
            // Estado compartido: guarda el outfit para que aparezca en Mis outfits.
            var outfit = new menu_principal.Outfit
            {
                Nombre = txtNombreOutfit.Text,
                Camisa = cmbCamisa.Text,
                Pantalon = cmbPantalon.Text,
                Zapato = cmbZapato.Text,
                Ocasion = cmbOcasion.Text,
                Clima = cmbClima.Text,
                PrendaCamisa = cmbCamisa.SelectedItem as menu_principal.Prenda,
                PrendaPantalon = cmbPantalon.SelectedItem as menu_principal.Prenda,
                PrendaZapato = cmbZapato.SelectedItem as menu_principal.Prenda
            };

            menu_principal.AppState.Outfits.Add(outfit);

            // MessageBox muestra los valores escritos o seleccionados en los componentes del formulario.
            MessageBox.Show(
        "Outfit Guardado" +
        "\nNombre: " + txtNombreOutfit.Text +
        "\nCamisa: " + cmbCamisa.Text +
        "\nPantalón: " + cmbPantalon.Text +
        "\nZapato: " + cmbZapato.Text +
        "\nOcasión: " + cmbOcasion.Text +
        "\nClima: " + cmbClima.Text);
        }

        // Evento del componente label5. Se conserva para mantener la vinculación creada por el diseñador.
        private void label5_Click(object sender, EventArgs e)
        {

        }

        // Evento del componente label8. Se conserva para mantener la vinculación creada por el diseñador.
        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
