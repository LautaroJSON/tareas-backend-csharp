using TareasApi.Models;

namespace TareasApi.Services
{
    public interface ITareaService
    {
        List<Tarea> GetAll();
        Tarea? GetById(int id);
        Tarea Create(Tarea tarea);
        bool Update(int id, Tarea tareaActualizada);
        bool Delete(int id);
    }
}