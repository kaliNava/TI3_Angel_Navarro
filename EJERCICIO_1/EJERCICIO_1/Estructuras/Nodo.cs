using EJERCICIO_1.Models;

namespace EJERCICIO_1.Estructuras
{
    // Representa un nodo de la lista enlazada
    public class Nodo
    {
        // Dato almacenado en el nodo
        public Persona Dato { get; set; }

        // Referencia al siguiente nodo
        public Nodo Siguiente { get; set; }

        public Nodo(Persona dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}