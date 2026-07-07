using Microsoft.EntityFrameworkCore;

namespace Kanbapp.Entities
{
    public class ArchivoAdjunto
    {
        public Guid Id { get; set; }
        public int TareaId { get; set; }
        public Tarea Tarea { get; set; }
        [Unicode(false)]
        public string Url { get; set; }
        public string NombreArchivo { get; set; }
        public int Orden { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
