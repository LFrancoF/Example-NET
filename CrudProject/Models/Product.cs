namespace CrudProject.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        //Clave foranea
        public int CategoriaId { get; set; }

        //Navegacion
        public required Categoria Categoria { get; set; }
    }
}
