namespace EJERCICIO_2.Models
{
    // Representa los metadatos principales de una imagen seleccionada
    public class MetaImagen
    {
        // Nombre del archivo de imagen
        public string NombreArchivo { get; set; }

        // Extensión o formato del archivo (jpg, png, bmp, etc.)
        public string Formato { get; set; }

        // Dimensiones de la imagen en ancho x alto
        public string Dimensiones { get; set; }

        // Tamaño del archivo en bytes
        public long TamanoBytes { get; set; }

        // Fecha de última modificación del archivo
        public string FechaModificacion { get; set; }

        public MetaImagen() { }

        public MetaImagen(string nombreArchivo, string formato, string dimensiones, long tamanoBytes, string fechaModificacion)
        {
            NombreArchivo = nombreArchivo;
            Formato = formato;
            Dimensiones = dimensiones;
            TamanoBytes = tamanoBytes;
            FechaModificacion = fechaModificacion;
        }

        // Devuelve una representación en texto para mostrar en el ListBox
        public override string ToString()
        {
            return $"Archivo: {NombreArchivo} | Formato: {Formato} | Dimensiones: {Dimensiones} | Bytes: {TamanoBytes} | Fecha: {FechaModificacion}";
        }
    }
}