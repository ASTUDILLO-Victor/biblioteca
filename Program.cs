using biblioteca.model;

Biblioteca bib = new Biblioteca();

// Materiales
bib.AgregarMaterial(new Libro("L001", "Clean Code", "Robert Martin", 2008, 464, "Tecnología"));
bib.AgregarMaterial(new Libro("L002", "The Pragmatic Programmer", "David Thomas", 1999, 352, "Tecnología"));
bib.AgregarMaterial(new Revista("R001", "National Geographic", "NG Editorial", 2024, 245));

// Usuarios
bib.RegistrarUsuario(new Usuario("U001", "Victor", "victor@mail.com"));
bib.RegistrarUsuario(new Usuario("U002", "Ana", "ana@mail.com"));

// Préstamos
bib.PrestarMaterial("L001", "U001");
bib.PrestarMaterial("L001", "U002"); // debe fallar — ya prestado
bib.PrestarMaterial("L002", "U001");
bib.DevolverMaterial("L001");
bib.PrestarMaterial("L001", "U002"); // ahora sí funciona

// Consultas
bib.MostrarDisponibles();
bib.MostrarHistorialUsuario("U001");

// Persistencia
bib.GuardarDatos("biblioteca.json");
Console.WriteLine("Datos guardados");