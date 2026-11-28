namespace menu_principal
{
    // Herencia: la vista previa también hereda de la clase Form.
    public class OutfitPreviewForm : Form
    {
        // Formulario que muestra los outfits guardados y sus prendas.
        private readonly FlowLayoutPanel panelOutfits;

        public OutfitPreviewForm(IEnumerable<Outfit> outfits, string titulo)
        {
            Text = titulo;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(800, 520);
            BackColor = Color.LightYellow;

            // Objeto: panel que organiza visualmente los outfits mostrados.
            panelOutfits = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12)
            };
            Controls.Add(panelOutfits);

            var permiteSeleccion = titulo == "Mis outfits";

            foreach (var outfit in outfits)
            {
                AgregarOutfit(outfit, permiteSeleccion);
            }
        }

        private void AgregarOutfit(Outfit outfit, bool permiteSeleccion)
        {
            var grupo = new GroupBox
            {
                Text = string.IsNullOrWhiteSpace(outfit.Nombre) ? "Outfit" : outfit.Nombre,
                Width = 750,
                Height = 190,
                ForeColor = Color.LightSkyBlue,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Margin = new Padding(0, 0, 0, 10)
            };

            var prendas = new[]
            {
                (Titulo: "Camisa", Nombre: outfit.Camisa, Prenda: outfit.PrendaCamisa),
                (Titulo: "Pantalón", Nombre: outfit.Pantalon, Prenda: outfit.PrendaPantalon),
                (Titulo: "Zapato", Nombre: outfit.Zapato, Prenda: outfit.PrendaZapato)
            };

            for (var indice = 0; indice < prendas.Length; indice++)
            {
                var prenda = prendas[indice];
                var contenedor = new Panel
                {
                    Location = new Point(15 + indice * 240, 30),
                    Size = new Size(220, 145)
                };

                var etiqueta = new Label
                {
                    Text = string.IsNullOrWhiteSpace(prenda.Nombre)
                        ? prenda.Titulo
                        : $"{prenda.Titulo}: {prenda.Nombre}",
                    AutoSize = true,
                    Location = new Point(0, 0),
                    ForeColor = Color.Black,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
                contenedor.Controls.Add(etiqueta);

                var imagen = new PictureBox
                {
                    Location = new Point(0, 24),
                    Size = new Size(130, 110),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle,
                    Image = ObtenerImagen(prenda.Prenda, prenda.Nombre, prenda.Titulo),
                    Cursor = permiteSeleccion ? Cursors.Hand : Cursors.Default
                };

                if (indice == 0)
                {
                    var detalles = new Label
                    {
                        Text = $"Ocasión: {outfit.Ocasion}    Clima: {outfit.Clima}",
                        Location = new Point(0, 165),
                        Size = new Size(700, 20),
                        ForeColor = Color.Black,
                        Font = new Font("Segoe UI", 9F, FontStyle.Regular)
                    };
                    grupo.Controls.Add(detalles);
                }

                if (permiteSeleccion)
                {
                    imagen.Click += imagen_Click;
                }

                contenedor.Controls.Add(imagen);
                grupo.Controls.Add(contenedor);
            }

            panelOutfits.Controls.Add(grupo);
        }

        private static void imagen_Click(object? sender, EventArgs e)
        {
            if (sender is not PictureBox imagen || imagen.Image == null)
            {
                return;
            }

            if (imagen.Tag is true)
            {
                imagen.Location = new Point(imagen.Location.X + 10, imagen.Location.Y + 8);
                imagen.Size = new Size(imagen.Size.Width - 20, imagen.Size.Height - 16);
                imagen.BorderStyle = BorderStyle.FixedSingle;
                imagen.Tag = false;
            }
            else
            {
                imagen.Location = new Point(imagen.Location.X - 10, imagen.Location.Y - 8);
                imagen.Size = new Size(imagen.Size.Width + 20, imagen.Size.Height + 16);
                imagen.BorderStyle = BorderStyle.Fixed3D;
                imagen.BringToFront();
                imagen.Tag = true;
            }
        }

        private void InitializeComponent()
        {

        }

        private static Image? ObtenerImagen(Prenda? prenda, string nombre, string tipo)
        {
            prenda ??= AppState.Prendas.FirstOrDefault(
                candidata => AppState.EsTipo(candidata, tipo) && candidata.Nombre == nombre);

            return prenda?.Imagen == null ? null : new Bitmap(prenda.Imagen);
        }
    }
}
