namespace GestionEstudiantes.Validators
{
    public class RegexPatterns
    {
        //Patron para nombres de personas
        public const string NombreValido = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]{2,10}(\s[a-zA-ZáéíóúÁÉÍÓÚñÑ]{2,10}){0,5}$";
        // [COMPLETAR] Patrón para nombres (letras, espacios, tildes, ñ) 
        public const string SoloLetras = @"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$";

        // [COMPLETAR] Patrón para email 
        public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        // [COMPLETAR] Patrón para teléfono (formato: +569XXXXXXXX o 9XXXXXXXX) 
        public const string Telefono = @"^(\+569|9)\d{8}$";

        // [COMPLETAR] Patrón para RUT chileno (ejemplo: 12345678-9) 
        public const string Rut = @"^\d{7,8}-[\dkK]$";

        // [COMPLETAR] Patrón para código postal (5 dígitos) 
        public const string CodigoPostal = @"^\d{5}$";
    }
}
