namespace GestionEstudiantes.Validators
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public List<ValidationError> Errors { get; set; } = new();
        // [COMPLETAR] Método que agrega un error a la lista
        public void AddError(string propertyName, string errorMessage)
        {
            // [COMPLETAR CÓDIGO]
            Errors.Add(new ValidationError(propertyName,errorMessage));
        }
        // [COMPLETAR] Método que retorna un resumen de todos los errores
        // Ejemplo: "Nombre: El nombre es requerido; Edad: Edad inválida"
        public string GetErrorsSummary()
        {
            // [COMPLETAR CÓDIGO]
            return string.Join("; ", Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}"));
        }
    }
}
