using System.Collections.Generic;
using EJERCICIO_1.Models;

namespace EJERCICIO_1.Estructuras
{
    // Implementa una lista enlazada simple desde cero para almacenar personas
    public class ListaEnlazadaPersonas
    {
        // Referencia al primer nodo de la lista
        private Nodo cabeza;

        public ListaEnlazadaPersonas()
        {
            cabeza = null;
        }

        // Indica si la lista está vacía
        public bool EstaVacia()
        {
            return cabeza == null;
        }

        // Inserta un nuevo nodo al inicio de la lista
        public void InsertarInicio(Persona persona)
        {
            Nodo nuevo = new Nodo(persona);
            nuevo.Siguiente = cabeza;
            cabeza = nuevo;
        }

        // Inserta un nuevo nodo al final de la lista
        public void InsertarFinal(Persona persona)
        {
            Nodo nuevo = new Nodo(persona);

            if (EstaVacia())
            {
                cabeza = nuevo;
                return;
            }

            Nodo actual = cabeza;

            while (actual.Siguiente != null)
            {
                actual = actual.Siguiente;
            }

            actual.Siguiente = nuevo;
        }

        // Inserta un nuevo nodo en una posición específica
        public void InsertarEnPosicion(Persona persona, int posicion)
        {
            if (posicion <= 0 || EstaVacia())
            {
                InsertarInicio(persona);
                return;
            }

            Nodo nuevo = new Nodo(persona);
            Nodo actual = cabeza;
            int indice = 0;

            while (actual.Siguiente != null && indice < posicion - 1)
            {
                actual = actual.Siguiente;
                indice++;
            }

            nuevo.Siguiente = actual.Siguiente;
            actual.Siguiente = nuevo;
        }

        // Elimina un nodo por código
        public bool EliminarPorCodigo(string codigo)
        {
            if (EstaVacia())
                return false;

            if (cabeza.Dato.Codigo.ToLower() == codigo.ToLower())
            {
                cabeza = cabeza.Siguiente;
                return true;
            }

            Nodo actual = cabeza;

            while (actual.Siguiente != null &&
                   actual.Siguiente.Dato.Codigo.ToLower() != codigo.ToLower())
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente == null)
                return false;

            actual.Siguiente = actual.Siguiente.Siguiente;
            return true;
        }

        // Busca una persona por código
        public Persona BuscarPorCodigo(string codigo)
        {
            Nodo actual = cabeza;

            while (actual != null)
            {
                if (actual.Dato.Codigo.ToLower() == codigo.ToLower())
                    return actual.Dato;

                actual = actual.Siguiente;
            }

            return null;
        }

        // Devuelve todos los elementos de la lista en una colección auxiliar
        public List<Persona> ObtenerTodos()
        {
            List<Persona> lista = new List<Persona>();
            Nodo actual = cabeza;

            while (actual != null)
            {
                lista.Add(actual.Dato);
                actual = actual.Siguiente;
            }

            return lista;
        }

        // Cuenta cuántos nodos hay en la lista
        public int Contar()
        {
            int contador = 0;
            Nodo actual = cabeza;

            while (actual != null)
            {
                contador++;
                actual = actual.Siguiente;
            }

            return contador;
        }
    }
}