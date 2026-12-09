namespace AppCore;

public class ProyectosService
{
    private readonly List<Proyecto> proyectos = new()
    {
        new() { Id = 1, Nombre = "Rediseño Web Corporativo" },
        new() { Id = 2, Nombre = "Migración a la Nube" },
        new() { Id = 3, Nombre = "App Móvil de Ventas" }
    };

    public List<Proyecto> ObtenerTodos()
    {
        return proyectos;
    }

    public void Agregar(Proyecto proyecto)
    {
        proyecto.Id = proyectos.Count == 0 ? 1 : proyectos.Max(p => p.Id) + 1;
        proyectos.Add(proyecto);
    }
}
