namespace biblioteca.Interface
{
    public interface IPrestable
    {
       void Prestar(string usuarioId);
        void Devolver();
        bool EstaDisponible();
    }

    
}