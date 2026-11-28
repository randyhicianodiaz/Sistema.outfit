using System.Globalization;
using System.Drawing.Imaging;
using System.Text;
using System.Text.Json;

namespace menu_principal
{
    // Clase: representa una prenda y sus datos.
    public class Prenda
    {
        // Encapsulamiento: las propiedades controlan el acceso a los datos de la prenda.
        public string Nombre { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string Color { get; set; } = "";
        public string Talla { get; set; } = "";
        public string Genero { get; set; } = "";
        public Image? Imagen { get; set; }

        public override string ToString()
        {
            return Nombre;
        }
    }

    // Clase: representa un conjunto de prendas.
    public class Outfit
    {
        public string Nombre { get; set; } = "";
        public string Camisa { get; set; } = "";
        public string Pantalon { get; set; } = "";
        public string Zapato { get; set; } = "";
        public string Ocasion { get; set; } = "";
        public string Clima { get; set; } = "";
        public Prenda? PrendaCamisa { get; set; }
        public Prenda? PrendaPantalon { get; set; }
        public Prenda? PrendaZapato { get; set; }
    }

    // Clase estática: centraliza el estado compartido de la aplicación.
    public static class AppState
    {
        // Variables de tipo lista: almacenan las prendas y outfits en memoria.
        public static List<Prenda> Prendas { get; } = new();
        public static List<Outfit> Outfits { get; } = new();
        public static string GeneroActual { get; set; } = "";

        // Guarda la prenda que el usuario seleccionó para que otros formularios puedan usarla.
        public static Prenda? PrendaSeleccionada { get; set; }

        private static readonly string ArchivoPrendas = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GeneradorDeOutfits",
            "prendas.json");

        static AppState()
        {
            CargarPrendas();
        }

        public static Outfit? OutfitDeHoy => Outfits.LastOrDefault();

        public static bool EsTipo(Prenda prenda, string tipo)
        {
            return Normalizar(prenda.Tipo) == Normalizar(tipo);
        }

        public static bool EsGenero(Prenda prenda, string genero)
        {
            return Normalizar(prenda.Genero) == Normalizar(genero);
        }

        public static void GuardarPrendas()
        {
            var datos = Prendas.Select(prenda => new PrendaPersistida
            {
                Nombre = prenda.Nombre,
                Tipo = prenda.Tipo,
                Color = prenda.Color,
                Talla = prenda.Talla,
                Genero = prenda.Genero,
                Imagen = ImagenAString(prenda.Imagen)
            }).ToList();

            var directorio = Path.GetDirectoryName(ArchivoPrendas)!;
            Directory.CreateDirectory(directorio);
            File.WriteAllText(ArchivoPrendas, JsonSerializer.Serialize(datos));
        }

        private static void CargarPrendas()
        {
            if (!File.Exists(ArchivoPrendas))
            {
                return;
            }

            var datos = JsonSerializer.Deserialize<List<PrendaPersistida>>(
                File.ReadAllText(ArchivoPrendas));

            if (datos == null)
            {
                return;
            }

            foreach (var dato in datos)
            {
                Prendas.Add(new Prenda
                {
                    Nombre = dato.Nombre,
                    Tipo = dato.Tipo,
                    Color = dato.Color,
                    Talla = dato.Talla,
                    Genero = dato.Genero,
                    Imagen = StringAImagen(dato.Imagen)
                });
            }
        }

        private static string? ImagenAString(Image? imagen)
        {
            if (imagen == null)
            {
                return null;
            }

            using var memoria = new MemoryStream();
            imagen.Save(memoria, ImageFormat.Png);
            return Convert.ToBase64String(memoria.ToArray());
        }

        private static Image? StringAImagen(string? datos)
        {
            if (string.IsNullOrWhiteSpace(datos))
            {
                return null;
            }

            using var memoria = new MemoryStream(Convert.FromBase64String(datos));
            using var imagen = Image.FromStream(memoria);
            return new Bitmap(imagen);
        }

        private sealed class PrendaPersistida
        {
            public string Nombre { get; set; } = "";
            public string Tipo { get; set; } = "";
            public string Color { get; set; } = "";
            public string Talla { get; set; } = "";
            public string Genero { get; set; } = "";
            public string? Imagen { get; set; }
        }

        private static string Normalizar(string texto)
        {
            var normalizado = texto.Trim().Normalize(NormalizationForm.FormD);
            var caracteres = normalizado
                .Where(caracter => CharUnicodeInfo.GetUnicodeCategory(caracter) != UnicodeCategory.NonSpacingMark);

            return new string(caracteres.ToArray()).Normalize(NormalizationForm.FormC);
        }
    }
}
