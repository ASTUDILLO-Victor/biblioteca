using System.ComponentModel;
using biblioteca.Interface;
namespace biblioteca.model
{
    class Libro : Material,IPrestable
    {
        public int Pagina {get;set;}
        public string Genero {get;set;}
       public Libro(string id, string titulo, string autor, int anio, int pagina, string genero) 
            : base(id, titulo, autor, anio) 
        {
            this.Pagina = pagina;
            this.Genero=genero;
        }

        public override string TipoMaterial()
        {
            return "fisico";
        }


    public override string MostrarInfo()
        {
            return $"titulo = {Titulo}-{this.TipoMaterial()}\nanio={Anio}";
        }


    }
    
}