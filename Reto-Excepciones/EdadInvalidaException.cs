namespace RetoExcepciones;

/// <summary>
/// Excepción personalizada para edades fuera del rango permitido.
/// </summary>
public class EdadInvalidaException : Exception
{
    public EdadInvalidaException()
        : base("La edad debe estar entre 0 y 120 años")
    {
    }

    public EdadInvalidaException(string mensaje)
        : base(mensaje)
    {
    }
}
