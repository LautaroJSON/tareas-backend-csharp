using System.Text.Json;
using TareasApi.Models;

namespace TareasApi.Services;

public class TareaService : ITareaService
{
    private readonly string _rutaArchivo = Path.Combine("Data", "tareas.json");

    private List<Tarea> LeerArchivo()
    {
        if (!File.Exists(_rutaArchivo))
            return new List<Tarea>();

        string json = File.ReadAllText(_rutaArchivo);
        return JsonSerializer.Deserialize<List<Tarea>>(json) ?? new List<Tarea>();
    }

    private void GuardarArchivo(List<Tarea> tareas)
    {
        string json = JsonSerializer.Serialize(tareas, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_rutaArchivo, json);
    }

    public List<Tarea> GetAll() => LeerArchivo();

    public Tarea? GetById(int id) =>
        LeerArchivo().FirstOrDefault(t => t.Id == id);

    public Tarea Create(Tarea tarea)
    {
        var tareas = LeerArchivo();
        tarea.Id = tareas.Any() ? tareas.Max(t => t.Id) + 1 : 1;
        tareas.Add(tarea);
        GuardarArchivo(tareas);
        return tarea;
    }

    public bool Update(int id, Tarea tareaActualizada)
    {
        var tareas = LeerArchivo();
        var tarea = tareas.FirstOrDefault(t => t.Id == id);
        if (tarea is null) return false;

        tarea.Titulo = tareaActualizada.Titulo;
        tarea.Completada = tareaActualizada.Completada;
        GuardarArchivo(tareas);
        return true;
    }

    public bool Delete(int id)
    {
        var tareas = LeerArchivo();
        var tarea = tareas.FirstOrDefault(t => t.Id == id);
        if (tarea is null) return false;

        tareas.Remove(tarea);
        GuardarArchivo(tareas);
        return true;
    }
}