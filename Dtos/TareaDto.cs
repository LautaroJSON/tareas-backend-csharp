namespace TareasApi.Dtos;

public class TareaDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public bool Completada { get; set; }
    public int DiasDesdeCreacion { get; set; } // no existe en el Model, se calcula al mapear
}