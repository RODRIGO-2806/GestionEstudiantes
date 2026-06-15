using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GestionEstudiantes.Models;
using GestionEstudiantes.Services;
using GestionEstudiantes.Exceptions;

namespace GestionEstudiantes.Pages
{
    public class IndexModel : PageModel
    {
        private readonly EstudianteService _service;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(EstudianteService service, ILogger<IndexModel> logger)
        {
            _service = service;
            _logger = logger;
        }

        public List<Estudiante> Estudiantes { get; set; } = new();
        public EstadisticasEstudiantes? Estadisticas { get; set; }

        [BindProperty]
        public Estudiante NuevoEstudiante { get; set; } = new();

        public string? MensajeExito { get; set; }
        public string? MensajeError { get; set; }

        public async Task OnGetAsync()
        {
            await CargarDatosAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await CargarDatosAsync();
                return Page();
            }

            try
            {
                var nuevo = await _service.AgregarAsync(NuevoEstudiante);
                MensajeExito = $"Estudiante '{nuevo.Nombre}' agregado correctamente";
                NuevoEstudiante = new Estudiante();
                await CargarDatosAsync();
                return Page();
            }
            catch (ValidationException ex)
            {
                MensajeError = ex.Message;
                _logger.LogWarning(ex, "Error de validación");
            }
            catch (BusinessException ex)
            {
                MensajeError = ex.Message;
                _logger.LogWarning(ex, "Error de negocio");
            }
            catch (Exception ex)
            {
                MensajeError = "Ocurrió un error inesperado";
                _logger.LogError(ex, "Error al agregar estudiante");
            }

            await CargarDatosAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                await _service.EliminarAsync(id);
                MensajeExito = "Estudiante eliminado correctamente";
            }
            catch (NotFoundException ex)
            {
                MensajeError = ex.Message;
            }
            catch (Exception ex)
            {
                MensajeError = "Error al eliminar el estudiante";
                _logger.LogError(ex, "Error al eliminar estudiante {id}", id);
            }

            await CargarDatosAsync();
            return Page();
        }

        private async Task CargarDatosAsync()
        {
            try
            {
                Estudiantes = await _service.ObtenerTodosAsync();
                Estadisticas = await _service.ObtenerEstadisticasAsync();
            }
            catch (Exception ex)
            {
                MensajeError = "Error al cargar los datos";
                _logger.LogError(ex, "Error al cargar estudiantes");
                Estudiantes = new List<Estudiante>();
            }
        }
    }
}