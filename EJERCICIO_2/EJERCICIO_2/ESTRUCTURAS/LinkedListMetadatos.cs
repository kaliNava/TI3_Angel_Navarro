using System.Collections.Generic;
using EJERCICIO_2.Models;

namespace EJERCICIO_2.Estructuras
{
    // Clase que administra una LinkedList de metadatos de imágenes
    public class LinkedListMetadatos
    {
        // Lista enlazada provista por C#
        private LinkedList<MetaImagen> lista = new LinkedList<MetaImagen>();

        // Inserta un elemento al inicio
        public void InsertarInicio(MetaImagen meta)
        {
            lista.AddFirst(meta);
        }

        // Inserta un elemento al final
        public void InsertarFinal(MetaImagen meta)
        {
            lista.AddLast(meta);
        }

        // Inserta un elemento en una posición intermedia
        public void InsertarEnPosicion(MetaImagen meta, int posicion)
        {
            // Si la lista está vacía o la posición es menor o igual a cero, se inserta al inicio
            if (lista.Count == 0 || posicion <= 0)
            {
                lista.AddFirst(meta);
                return;
            }

            // Si la posición es mayor o igual al tamaño actual, se inserta al final
            if (posicion >= lista.Count)
            {
                lista.AddLast(meta);
                return;
            }

            // Se recorre la lista hasta ubicar el nodo donde se insertará antes
            LinkedListNode<MetaImagen> actual = lista.First;
            int indice = 0;

            while (actual != null && indice < posicion)
            {
                actual = actual.Next;
                indice++;
            }

            if (actual != null)
                lista.AddBefore(actual, meta);
            else
                lista.AddLast(meta);
        }

        // Busca un registro por nombre de archivo
        public MetaImagen BuscarPorNombre(string nombre)
        {
            foreach (MetaImagen item in lista)
            {
                if (item.NombreArchivo.ToLower() == nombre.ToLower())
                    return item;
            }

            return null;
        }

        // Elimina un registro por nombre de archivo
        public bool EliminarPorNombre(string nombre)
        {
            LinkedListNode<MetaImagen> actual = lista.First;

            while (actual != null)
            {
                if (actual.Value.NombreArchivo.ToLower() == nombre.ToLower())
                {
                    lista.Remove(actual);
                    return true;
                }

                actual = actual.Next;
            }

            return false;
        }

        // Devuelve todos los elementos en una lista auxiliar
        public List<MetaImagen> ObtenerTodos()
        {
            return new List<MetaImagen>(lista);
        }

        // Devuelve la cantidad de elementos almacenados
        public int Contar()
        {
            return lista.Count;
        }

        // Limpia completamente la lista
        public void LimpiarTodo()
        {
            lista.Clear();
        }
    }
}