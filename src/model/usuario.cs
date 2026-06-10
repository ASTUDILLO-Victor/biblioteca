using System;
using System.Collections.Generic;

namespace biblioteca.model
{
    public class Usuario
    {
        // Propiedades básicas del usuario
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }

        // Lista para almacenar los títulos o IDs de los materiales prestados
        public Dictionary<string,List<Material>> HistorialPrestamos { get; set; }

        // Constructor para inicializar el usuario
        public Usuario(string id, string nombre, string email)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Email = email;
            
            // Es una buena práctica inicializar la lista aquí para que no sea null
           this.HistorialPrestamos = new Dictionary<string, List<Material>>();
        }

        public void RegistrarEnHistorial(Material material)
        {


            // 2. Si es la primera vez que el usuario se lleva algo en ESTA fecha,
            // creamos una nueva lista vacía para ese día en el diccionario.
            if (!HistorialPrestamos.ContainsKey(Id))
            {
                HistorialPrestamos[Id] = new List<Material>();
            }

            // 3. Añadimos el material a la lista de esa fecha
            HistorialPrestamos[Id].Add(material);
        }
    }
}