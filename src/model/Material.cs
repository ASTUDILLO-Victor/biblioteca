using System.Data.Common;

namespace biblioteca.model
{
    public abstract class Material
    {
        public string Id {get;set;}
        public string Titulo {get;set;}

        public string Autor {get; set;}
        public int Anio {get; set;}
        private bool disponible = true ;
        public string UsuarioPrestadoId { get; private set; } = "";



        public abstract string TipoMaterial();

        public Material(string id, string titulo, string autor, int anio)
        {
            this.Id = id;
            this.Titulo = titulo;
            this.Autor = autor;
            this.Anio = anio;
        }

        public virtual string MostrarInfo()
        {
            return $"id = {Id}|titulo = {Titulo}\nautor = {Autor}\nanio={Anio}";
        }

         public void Prestar(string usuarioId)
    {

        if (disponible)
        {
            disponible = false;
            UsuarioPrestadoId = usuarioId;
            Console.WriteLine($"Has prestado el libro: {Titulo}");
        }
        else
        {
            Console.WriteLine($"El libro {Titulo} no está disponible para prestar.");
        }
    }

    public void Devolver()
    {
        if (disponible)
        {
            Console.WriteLine($"este libro no se puede devolver porque no está prestado: {Titulo}");
        }
        else
        {
            disponible = true;
            UsuarioPrestadoId = "";
            Console.WriteLine($"Has devuelto el libro: {Titulo}");
        }
    }

    public bool EstaDisponible()
    {
        return disponible;
    }

    }
    
}