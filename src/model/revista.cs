using biblioteca.Interface;
namespace biblioteca.model
{
    class Revista : Material,IPrestable
    {
        public int NumeroEdicion {get;set;}
       
       public Revista(string id, string titulo, string autor, int anio, int numeroEdicion) 
            : base(id, titulo, autor, anio) 
        {
            this.NumeroEdicion = numeroEdicion;
            
        }

        public override string TipoMaterial()
        {
            return "virtual";
        }

    public override string MostrarInfo()
        {
            
            return $"titulo = {Titulo}-{this.TipoMaterial()}\nanio={Anio}";
        }
    }
    
}