using biblioteca.model;
namespace biblioteca.contenedor
{
    public class DatosBiblioteca
    {
        public List<Material> Materiales { get; set; } = new List<Material>();
        public List<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}