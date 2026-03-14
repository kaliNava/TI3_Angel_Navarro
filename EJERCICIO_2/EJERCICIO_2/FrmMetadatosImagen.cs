using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using EJERCICIO_2.Models;
using EJERCICIO_2.Estructuras;

namespace EJERCICIO_2
{
    public partial class FrmMetadatosImagen : Form
    {
        // Estructura principal basada en LinkedList
        private LinkedListMetadatos listaMetadatos = new LinkedListMetadatos();

        public FrmMetadatosImagen()
        {
            InitializeComponent();
        }

        // Evento de carga del formulario
        private void FrmMetadatosImagen_Load(object sender, EventArgs e)
        {
            lblResultado.Text = "Resultado:";

            // Configuración inicial del PictureBox
            picImagen.SizeMode = PictureBoxSizeMode.Zoom;

            // Los TextBox de metadatos se dejan solo lectura
            txtNombreArchivo.ReadOnly = true;
            txtFormato.ReadOnly = true;
            txtDimensiones.ReadOnly = true;
            txtTamanoBytes.ReadOnly = true;
            txtFechaModificacion.ReadOnly = true;
        }

        // Selecciona una imagen y carga automáticamente sus metadatos en pantalla
        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Seleccionar imagen";
            openFileDialog1.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string ruta = openFileDialog1.FileName;

                try
                {
                    // Muestra la imagen en el PictureBox
                    picImagen.Image = Image.FromFile(ruta);

                    // Obtiene información del archivo
                    FileInfo archivo = new FileInfo(ruta);

                    txtNombreArchivo.Text = archivo.Name;
                    txtFormato.Text = archivo.Extension.Replace(".", "").ToUpper();

                    using (Image img = Image.FromFile(ruta))
                    {
                        txtDimensiones.Text = $"{img.Width} x {img.Height}";
                    }

                    txtTamanoBytes.Text = archivo.Length.ToString();
                    txtFechaModificacion.Text = archivo.LastWriteTime.ToString("dd/MM/yyyy HH:mm:ss");

                    lblResultado.Text = "Resultado: Imagen cargada correctamente.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error al cargar la imagen: " + ex.Message);
                }
            }
        }

        // Crea un objeto MetaImagen usando los datos mostrados en pantalla
        private MetaImagen ObtenerMetaDesdeFormulario()
        {
            if (txtNombreArchivo.Text.Trim() == "")
            {
                MessageBox.Show("Debe seleccionar una imagen primero.");
                return null;
            }

            // Validación para evitar nombres repetidos
            MetaImagen existente = listaMetadatos.BuscarPorNombre(txtNombreArchivo.Text.Trim());
            if (existente != null)
            {
                MessageBox.Show("Ya existe un registro con ese nombre de archivo.");
                return null;
            }

            return new MetaImagen(
                txtNombreArchivo.Text.Trim(),
                txtFormato.Text.Trim(),
                txtDimensiones.Text.Trim(),
                long.Parse(txtTamanoBytes.Text.Trim()),
                txtFechaModificacion.Text.Trim()
            );
        }

        // Muestra todos los registros guardados en la LinkedList
        private void MostrarLista()
        {
            lstMetadatos.Items.Clear();

            var lista = listaMetadatos.ObtenerTodos();

            if (lista.Count == 0)
            {
                lstMetadatos.Items.Add("La lista está vacía.");
                return;
            }

            for (int i = 0; i < lista.Count; i++)
            {
                lstMetadatos.Items.Add($"[{i}] {lista[i]}");
            }
        }

        // Limpia los campos del formulario
        private void LimpiarCampos()
        {
            txtNombreArchivo.Clear();
            txtFormato.Clear();
            txtDimensiones.Clear();
            txtTamanoBytes.Clear();
            txtFechaModificacion.Clear();
            txtPosicion.Clear();
            txtBuscar.Clear();
            txtEliminar.Clear();

            picImagen.Image = null;
            txtPosicion.Focus();
        }

        // Inserta el metadato al inicio de la LinkedList
        private void btnInsertarInicio_Click(object sender, EventArgs e)
        {
            MetaImagen meta = ObtenerMetaDesdeFormulario();
            if (meta == null) return;

            listaMetadatos.InsertarInicio(meta);
            MostrarLista();

            lblResultado.Text = "Resultado: Metadato insertado al inicio.";
            LimpiarCampos();
        }

        // Inserta el metadato al final de la LinkedList
        private void btnInsertarFinal_Click(object sender, EventArgs e)
        {
            MetaImagen meta = ObtenerMetaDesdeFormulario();
            if (meta == null) return;

            listaMetadatos.InsertarFinal(meta);
            MostrarLista();

            lblResultado.Text = "Resultado: Metadato insertado al final.";
            LimpiarCampos();
        }

        // Inserta el metadato en una posición específica
        private void btnInsertarMedio_Click(object sender, EventArgs e)
        {
            MetaImagen meta = ObtenerMetaDesdeFormulario();
            if (meta == null) return;

            if (!int.TryParse(txtPosicion.Text.Trim(), out int posicion))
            {
                MessageBox.Show("Debe ingresar una posición válida.");
                return;
            }

            if (posicion < 0)
            {
                MessageBox.Show("La posición no puede ser negativa.");
                return;
            }

            listaMetadatos.InsertarEnPosicion(meta, posicion);
            MostrarLista();

            lblResultado.Text = $"Resultado: Metadato insertado en la posición {posicion}.";
            LimpiarCampos();
        }

        // Busca un metadato por nombre de archivo
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtBuscar.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Ingrese el nombre del archivo a buscar.");
                return;
            }

            MetaImagen meta = listaMetadatos.BuscarPorNombre(nombre);

            if (meta == null)
            {
                lblResultado.Text = "Resultado: Registro no encontrado.";
                MessageBox.Show("No se encontró un registro con ese nombre.");
                return;
            }

            lblResultado.Text = $"Resultado: Encontrado -> {meta}";
        }

        // Elimina un metadato por nombre de archivo
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string nombre = txtEliminar.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Ingrese el nombre del archivo a eliminar.");
                return;
            }

            bool eliminado = listaMetadatos.EliminarPorNombre(nombre);

            if (eliminado)
            {
                MostrarLista();
                lblResultado.Text = $"Resultado: Registro {nombre} eliminado correctamente.";
                txtEliminar.Clear();
            }
            else
            {
                lblResultado.Text = "Resultado: No se encontró el registro a eliminar.";
                MessageBox.Show("No existe un registro con ese nombre.");
            }
        }

        // Muestra el contenido completo de la lista
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarLista();
            lblResultado.Text = $"Resultado: Lista mostrada. Total de registros: {listaMetadatos.Contar()}";
        }

        // Limpia controles visuales
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lblResultado.Text = "Resultado:";
        }

        // Carga datos demo sin seleccionar imagen real
        private void btnDatosDemo_Click(object sender, EventArgs e)
        {
            if (listaMetadatos.Contar() > 0)
            {
                MessageBox.Show("La lista ya contiene registros.");
                return;
            }

            listaMetadatos.InsertarFinal(new MetaImagen("paisaje.jpg", "JPG", "1920 x 1080", 350000, "10/03/2026 08:30:00"));
            listaMetadatos.InsertarFinal(new MetaImagen("logo.png", "PNG", "800 x 800", 120000, "09/03/2026 14:15:00"));
            listaMetadatos.InsertarFinal(new MetaImagen("foto.bmp", "BMP", "1024 x 768", 500000, "08/03/2026 10:45:00"));

            MostrarLista();
            lblResultado.Text = "Resultado: Se cargaron datos demo.";
        }
    }
}