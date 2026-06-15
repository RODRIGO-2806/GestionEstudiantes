namespace GestionEstudiantes.Validators
{
    public static class RegexPatterns
    {
        public const string SoloLetras = @"^[a-zA-ZáéíóúüñÁÉÍÓÚÜÑ\s]+$";
        public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public const string Telefono = @"^(\+569|9)\d{8}$";
        public const string Rut = @"^\d{1,2}\.\d{3}\.\d{3}-[\dkK]$|^\d{7,8}-[\dkK]$";
        public const string CodigoPostal = @"^\d{5}$";
    }
}