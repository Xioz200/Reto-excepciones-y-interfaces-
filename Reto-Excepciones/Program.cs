using RetoExcepciones;

Console.WriteLine("=== RETO EXCEPCIONES: VALIDACIÓN DE EDAD ===");

try
{
    Console.Write("Introduce tu edad: ");
    string? entrada = Console.ReadLine();

    // Convertir la entrada a un número entero.
    int edad = int.Parse(entrada ?? string.Empty);

    // Validar el rango permitido, incluyendo 0 y 120.
    if (edad < 0 || edad > 120)
    {
        throw new EdadInvalidaException();
    }

    Console.WriteLine($"Edad válida: {edad} años.");
}
catch (FormatException)
{
    Console.WriteLine("Error: Debes introducir un número válido");
}
catch (EdadInvalidaException ex)
{
    Console.WriteLine(ex.Message);
}
catch (OverflowException)
{
    // También controla números demasiado grandes para el tipo int.
    Console.WriteLine("Error: El número ingresado está fuera del rango que puede manejar el programa.");
}
finally
{
    Console.WriteLine("Proceso de validación finalizado");
}
