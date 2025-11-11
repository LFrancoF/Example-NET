namespace CrudProject.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }

        //Relacion 1 a N
        public ICollection<Producto> Productos { get; set; } = [];
    }
}
