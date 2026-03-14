namespace EJERCICIO_1.Models
{
    // Representa un registro de persona dentro de la lista enlazada
    public class Persona
    {
        // Código único del registro
        public string Codigo { get; set; }

        // Nombre de la persona
        public string Nombre { get; set; }

        // Edad de la persona
        public int Edad { get; set; }

        public Persona() { }

        public Persona(string codigo, string nombre, int edad)
        {
            Codigo = codigo;
            Nombre = nombre;
            Edad = edad;
        }

        // Devuelve una representación de texto del objeto
        public override string ToString()
        {
            return $"Código: {Codigo} | Nombre: {Nombre} | Edad: {Edad}";
        }
    }
}