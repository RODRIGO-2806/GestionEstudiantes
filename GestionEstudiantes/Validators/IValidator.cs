namespace GestionEstudiantes.Validators
{
    public interface IValidator<T>
    {
        ValidationResult Valide(T valide);
        bool IsValid(T entity);
    }
}
