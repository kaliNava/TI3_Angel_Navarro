using System;
using System.Windows.Forms;
using EJERCICIO_1.Models;
using EJERCICIO_1.Estructuras;

namespace EJERCICIO_1
{
    public partial class FrmListaEnlazada : Form
    {
        // Instancia principal de la lista enlazada
        private ListaEnlazadaPersonas lista = new ListaEnlazadaPersonas();

        public FrmListaEnlazada()
        {
            InitializeComponent();
        }

        // Evento de carga inicial del formulario
        private void FrmListaEnlazada_Load(object sender, EventArgs e)
        {
            lblResultado.Text = "Resultado:";
        }

        // Obtiene los datos escritos en el formulario y construye un objeto Persona
        private Persona ObtenerPersonaDesdeFormulario()
        {
            string codigo = txtCodigo.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            // Validación de campos vacíos
            if (codigo == "" || nombre == "" || txtEdad.Text.Trim() == "")
            {
                MessageBox.Show("Debe completar Código, Nombre y Edad.");
                return null;
            }

            // Validación de edad numérica
            if (!int.TryParse(txtEdad.Text.Trim(), out int edad))
            {
                MessageBox.Show("La edad debe ser un número entero.");
                return null;
            }

            // Validación de edad no negativa
            if (edad < 0)
            {
                MessageBox.Show("La edad no puede ser negativa.");
                return null;
            }

            // Validación para no repetir códigos
            Persona existente = lista.BuscarPorCodigo(codigo);
            if (existente != null)
            {
                MessageBox.Show("Ya existe un registro con ese código.");
                return null;
            }

            return new Persona(codigo, nombre, edad);
        }

        // Muestra todos los registros almacenados en la lista enlazada dentro del ListBox
        private void MostrarLista()
        {
            lstDatos.Items.Clear();

            var personas = lista.ObtenerTodos();

            // Si no hay datos, se informa que la lista está vacía
            if (personas.Count == 0)
            {
                lstDatos.Items.Add("La lista está vacía.");
                return;
            }

            // Se recorre la lista y se muestra cada elemento
            for (int i = 0; i < personas.Count; i++)
            {
                lstDatos.Items.Add($"[{i}] {personas[i]}");
            }
        }

        // Limpia todas las cajas de texto del formulario
        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtEdad.Clear();
            txtPosicion.Clear();
            txtBuscar.Clear();
            txtEliminar.Clear();
            txtCodigo.Focus();
        }

        // Inserta un nuevo registro al inicio de la lista
        private void btnInsertarInicio_Click(object sender, EventArgs e)
        {
            Persona persona = ObtenerPersonaDesdeFormulario();
            if (persona == null) return;

            lista.InsertarInicio(persona);
            MostrarLista();

            lblResultado.Text = "Resultado: Registro insertado al inicio correctamente.";
            LimpiarCampos();
        }

        // Inserta un nuevo registro al final de la lista
        private void btnInsertarFinal_Click(object sender, EventArgs e)
        {
            Persona persona = ObtenerPersonaDesdeFormulario();
            if (persona == null) return;

            lista.InsertarFinal(persona);
            MostrarLista();

            lblResultado.Text = "Resultado: Registro insertado al final correctamente.";
            LimpiarCampos();
        }

        // Inserta un nuevo registro en una posición específica de la lista
        private void btnInsertarMedio_Click(object sender, EventArgs e)
        {
            Persona persona = ObtenerPersonaDesdeFormulario();
            if (persona == null) return;

            // Validación de posición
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

            lista.InsertarEnPosicion(persona, posicion);
            MostrarLista();

            lblResultado.Text = $"Resultado: Registro insertado en la posición {posicion}.";
            LimpiarCampos();
        }

        // Busca un registro por su código
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string codigo = txtBuscar.Text.Trim();

            if (codigo == "")
            {
                MessageBox.Show("Ingrese el código a buscar.");
                return;
            }

            Persona persona = lista.BuscarPorCodigo(codigo);

            // Si no encuentra el registro, muestra mensaje
            if (persona == null)
            {
                lblResultado.Text = "Resultado: Registro no encontrado.";
                MessageBox.Show("No se encontró ningún registro con ese código.");
                return;
            }

            // Si lo encuentra, lo muestra en el label de resultado
            lblResultado.Text = $"Resultado: Encontrado -> {persona}";
        }

        // Elimina un registro según el código ingresado
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string codigo = txtEliminar.Text.Trim();

            if (codigo == "")
            {
                MessageBox.Show("Ingrese el código a eliminar.");
                return;
            }

            bool eliminado = lista.EliminarPorCodigo(codigo);

            if (eliminado)
            {
                MostrarLista();
                lblResultado.Text = $"Resultado: Registro con código {codigo} eliminado correctamente.";
                txtEliminar.Clear();
            }
            else
            {
                lblResultado.Text = "Resultado: No se encontró el registro a eliminar.";
                MessageBox.Show("No existe un registro con ese código.");
            }
        }

        // Muestra el contenido actual de la lista enlazada
        private void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarLista();
            lblResultado.Text = $"Resultado: Lista mostrada. Total de registros: {lista.Contar()}";
        }

        // Limpia los controles del formulario
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lblResultado.Text = "Resultado:";
        }

        // Carga registros de ejemplo para pruebas rápidas
        private void btnDatosDemo_Click(object sender, EventArgs e)
        {
            // Evita cargar datos demo si ya existen registros
            if (lista.Contar() > 0)
            {
                MessageBox.Show("La lista ya contiene registros.");
                return;
            }

            lista.InsertarFinal(new Persona("P001", "Ana López", 20));
            lista.InsertarFinal(new Persona("P002", "Carlos Pérez", 25));
            lista.InsertarFinal(new Persona("P003", "María Gómez", 30));

            MostrarLista();
            lblResultado.Text = "Resultado: Se cargaron datos de ejemplo.";
        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }
    }
}