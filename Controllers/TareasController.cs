using Microsoft.AspNetCore.Mvc;
using TareasApi.Models;
using TareasApi.Services;
using TareasApi.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;

namespace TareasApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TareasController : ControllerBase
{
    private readonly ITareaService _tareaService;

    public TareasController(ITareaService tareaService)
    {
        _tareaService = tareaService;
    }

    // Método privado que mapea Model -> DTO. Esto es lo que haría AutoMapper por vos.
    private static TareaDto MapearADto(Tarea tarea)
    {
        return new TareaDto
        {
            Id = tarea.Id,
            Titulo = tarea.Titulo,
            Completada = tarea.Completada,
            DiasDesdeCreacion = (DateTime.Now - tarea.FechaCreacion).Days
        };
    }

    [HttpGet]
    public ActionResult<List<TareaDto>> ObtenerTodas()
    {
        var tareas = _tareaService.GetAll();
        return Ok(tareas.Select(MapearADto).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<TareaDto> ObtenerPorId(int id)
    {
        var tarea = _tareaService.GetById(id);
        if (tarea is null) return NotFound();
        return Ok(MapearADto(tarea));
    }

    [HttpPost]
    public ActionResult<TareaDto> Crear(CreateTareaDto dto)
    {
        var tarea = new Tarea { Titulo = dto.Titulo, Descripcion = dto.Descripcion };
        var nuevaTarea = _tareaService.Create(tarea);
        var resultado = MapearADto(nuevaTarea);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Id }, resultado);
    }

    [HttpPut("{id}")]
    public IActionResult Actualizar(int id, UpdateTareaDto dto)
    {
        var tarea = new Tarea { Titulo = dto.Titulo, Completada = dto.Completada };
        var actualizado = _tareaService.Update(id, tarea);
        if (!actualizado) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Eliminar(int id)
    {
        var eliminado = _tareaService.Delete(id);
        if (!eliminado) return NotFound();
        return NoContent();
    }
}