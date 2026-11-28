namespace Prendas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;
            this.Load += Form1_Load;
        }

        private void btnreturn2_Click(object? sender, EventArgs e)
        {
            Close();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Tipo
            cmbTipo.Items.Add("Camisa");
            cmbTipo.Items.Add("Pantalón");
            cmbTipo.Items.Add("Zapato");
            cmbTipo.Items.Add("Tenis");
            cmbTipo.Items.Add("Accesorio");

            // Talla
            cmbTalla.Items.Add("S");
            cmbTalla.Items.Add("M");
            cmbTalla.Items.Add("L");
            cmbTalla.Items.Add("XL");

            // Lista: muestra en la tabla las prendas que ya estaban guardadas.
            foreach (var prenda in menu_principal.AppState.Prendas)
            {
                dataGridView1.Rows.Add(
                    prenda.Nombre,
                    prenda.Tipo,
                    prenda.Color,
                    prenda.Talla);
            }
        }

        private void lbltipo_Click(object sender, EventArgs e)
        {

        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            // Objeto: se crea la prenda con los datos escritos por el usuario.
            var prenda = new menu_principal.Prenda
            {
                Nombre = txtnombre.Text,
                Tipo = cmbTipo.Text,
                Color = txtColor.Text,
                Talla = cmbTalla.Text,
                Genero = menu_principal.AppState.GeneroActual,
                Imagen = picturebofoto.Image
            };

            dataGridView1.Rows.Add(
              prenda.Nombre,
              prenda.Tipo,
              prenda.Color,
              prenda.Talla
          );

            // Estado compartido: la prenda queda disponible para Crear outfit.
            menu_principal.AppState.Prendas.Add(prenda);
            menu_principal.AppState.PrendaSeleccionada = prenda;
            menu_principal.AppState.GuardarPrendas();

            MessageBox.Show("Prenda agregada correctamente");
        }

        // Carga en los controles los datos de la fila seleccionada.
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtnombre.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            cmbTipo.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtColor.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            cmbTalla.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();

            // Selección compartida: Crear outfit usará esta prenda automáticamente.
            menu_principal.AppState.PrendaSeleccionada = new menu_principal.Prenda
            {
                Nombre = txtnombre.Text,
                Tipo = cmbTipo.Text,
                Color = txtColor.Text,
                Talla = cmbTalla.Text,
                Genero = menu_principal.AppState.GeneroActual,
                Imagen = picturebofoto.Image
            };
        }

        // Cambia las tallas según el tipo de prenda seleccionado.
        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbTalla.Items.Clear();

            // Para zapatos y tenis se utilizan medidas numéricas.
            if (cmbTipo.Text == "Zapato" || cmbTipo.Text == "Tenis")
            {
                cmbTalla.Items.Add("25");
                cmbTalla.Items.Add("30");
                cmbTalla.Items.Add("35");
                cmbTalla.Items.Add("40");
                cmbTalla.Items.Add("42");
                cmbTalla.Items.Add("45");
            }
            else
            {
                cmbTalla.Items.Add("S");
                cmbTalla.Items.Add("M");
                cmbTalla.Items.Add("L");
                cmbTalla.Items.Add("XL");
            }
        }

        private void Talla_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btncargarfoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                picturebofoto.Image = Image.FromFile(abrir.FileName);
            }
        }

        // Elimina la fila actualmente seleccionada.
        private void btneliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.Remove(dataGridView1.CurrentRow);
                MessageBox.Show("Prenda eliminada correctamente");
            }
            else
            {
                MessageBox.Show("Seleccione una prenda para eliminar");
            }
        }

        // Actualiza la fila seleccionada con los datos actuales del formulario.
        private void btneditar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.CurrentRow.Cells[0].Value = txtnombre.Text;
                dataGridView1.CurrentRow.Cells[1].Value = cmbTipo.Text;
                dataGridView1.CurrentRow.Cells[2].Value = txtColor.Text;
                dataGridView1.CurrentRow.Cells[3].Value = cmbTalla.Text;

                // Mantiene sincronizada la prenda seleccionada después de editarla.
                menu_principal.AppState.PrendaSeleccionada = new menu_principal.Prenda
                {
                    Nombre = txtnombre.Text,
                    Tipo = cmbTipo.Text,
                    Color = txtColor.Text,
                    Talla = cmbTalla.Text,
                    Genero = menu_principal.AppState.GeneroActual,
                    Imagen = picturebofoto.Image
                };

                MessageBox.Show("Prenda editada correctamente");
            }
        }

        // Busca una prenda por su nombre.
        private void btnbuscar_Click(object sender, EventArgs e)
        {
            // Variable local: representa cada fila recorrida en la tabla.
            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.Cells[0].Value != null)
                {
                    if (fila.Cells[0].Value.ToString().ToLower()
                        .Contains(txtBuscar.Text.ToLower()))
                    {
                        fila.Selected = true;
                        dataGridView1.CurrentCell = fila.Cells[0];

                        txtnombre.Text = fila.Cells[0].Value.ToString();
                        cmbTipo.Text = fila.Cells[1].Value.ToString();
                        txtColor.Text = fila.Cells[2].Value.ToString();
                        cmbTalla.Text = fila.Cells[3].Value.ToString();

                        return;
                    }
                }
            }

            MessageBox.Show("Prenda no encontrada");
        }

        // Evento que se ejecuta cuando cambia el texto del nombre.
        private void txtnombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
