using AppCore;

namespace AppMAUIBlazor.Services
{
    public class ProductoService
    {
        private readonly List<Proyecto> lista;

        public ProductoService()
        {
            lista = new List<Proyecto>();
            lista.Add(new Proyecto
            {
                Id = 1,
                Nombre = "Proyecto inicial"
            });
            lista.Add(new Proyecto
            {
                Id = 2,
                Nombre = "Segundo proyecto"
            });
        }

        public Task<List<Proyecto>> ListarProyectos()
        {
            return Task.FromResult(lista);
        }

        public Task<Proyecto?> ObtenerPorId(int id)
        {
            return Task.FromResult(lista.FirstOrDefault(p => p.Id == id));
        }

        public Task GuardarProyecto(Proyecto proyecto)
        {
            proyecto.Id = lista.Count == 0 ? 1 : lista.Max(p => p.Id) + 1;
            lista.Add(proyecto);
            return Task.CompletedTask;
        }
    }
}
