using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text.Json;
using biblioteca.contenedor;
using biblioteca.Interface;
namespace biblioteca.model;

public class Biblioteca
{
    // Atributos / Propiedades
    private List<Material> materiales;
    private List<Usuario> usuarios;

    // Constructor (opcional, pero ideal para inicializar las listas)
    public Biblioteca()
    {
        materiales = new List<Material>();
        usuarios = new List<Usuario>();
    }

    // Métodos
    public void AgregarMaterial(Material m)
    {
        bool SeEncuetra = materiales.Any(ma => ma.Id == m.Id);
        if (!SeEncuetra)
        {
            materiales.Add(m);
        }
    }

    public void RegistrarUsuario(Usuario u)
    {
        bool SeEncuetra = usuarios.Any(us => us.Id == u.Id);
        if (!SeEncuetra)
        {
            usuarios.Add(u);
        }
    }

   public void PrestarMaterial(string materialId, string usuarioId)
{
    var material = materiales.FirstOrDefault(ma => ma.Id == materialId);
    var usuario = usuarios.FirstOrDefault(us => us.Id == usuarioId);

    if (material == null) { Console.WriteLine("Material no encontrado"); return; }
    if (usuario == null) { Console.WriteLine("Usuario no encontrado"); return; }

    if (material is IPrestable prestable)
    {
        // ✅ Solo registra si estaba disponible
        if (prestable.EstaDisponible())
        {
            prestable.Prestar(usuarioId);
            usuario.RegistrarEnHistorial(material);
        }
        else
        {
            Console.WriteLine($"Error: '{material.Titulo}' ya está prestado");
        }
    }
}

    public void DevolverMaterial(string materialId)
    {
        var material = materiales.FirstOrDefault(ma => ma.Id == materialId);
        if (material is IPrestable prestable)
        {
            prestable.Devolver();
        }
    }

    public void MostrarDisponibles()
    {
        Console.WriteLine("=== Materiales disponibles ===");
        foreach (var material in materiales )
        {
            if (material is IPrestable mete)
            {
                if (mete.EstaDisponible())
                {
                    Console.WriteLine(material.MostrarInfo());
                }
            }
            
        }
    }

    public void MostrarHistorialUsuario(string usuarioId)
{
    var usuario = usuarios.FirstOrDefault(u => u.Id == usuarioId);
    
    if (usuario != null)
    {
        Console.WriteLine($"=== Historial de {usuario.Nombre} ===");
        
        foreach (var registro in usuario.HistorialPrestamos)
        {

            var listaMateriales = registro.Value; 

            foreach (var material in listaMateriales)
            {
                if (material is IPrestable mete)
                { 
                    Console.WriteLine($"  {material.Id}- {material.Titulo}");
                }
            }
        }
    }
    else
    {
        Console.WriteLine($"Error: El usuario con ID {usuarioId} no existe.");
    }
}

    public void GuardarDatos(string ruta)
    {
        // 1. Metemos nuestras listas privadas dentro del objeto contenedor
        var datos = new DatosBiblioteca
    {
        Materiales = this.materiales,
        Usuarios = this.usuarios
    };

    // 2. Lo convertimos a texto JSON (con "WriteIndented" para que sea legible)
    var opciones = new JsonSerializerOptions { WriteIndented = true };
    string jsonString = JsonSerializer.Serialize(datos, opciones);

    // 3. Lo guardamos en el archivo
    File.WriteAllText(ruta, jsonString);
    Console.WriteLine("¡Datos guardados exitosamente!");
    }

    public void CargarDatos(string ruta)
    {
        if (!File.Exists(ruta)) return;

        // 1. Leemos el archivo completo
        string jsonString = File.ReadAllText(ruta);

        // 2. Reconstruimos el objeto contenedor desde el JSON
        var datos = JsonSerializer.Deserialize<DatosBiblioteca>(jsonString);

        if (datos != null)
        {
            // 3. Volvemos a llenar nuestras listas internas
            this.materiales = datos.Materiales;
            this.usuarios = datos.Usuarios;
        }
    }
}