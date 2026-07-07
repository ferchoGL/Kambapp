namespace Kanbapp.Entities
{
    public class Paso
    {
        public Guid Id { get; set; }
        public int TareaId { get; set; }
        public Tarea Tarea { get; set; }
        public string Descripcion { get; set; }
        public bool Completado { get; set; }
        public int Orden { get; set; }

    }
}
