# Actividad: Interfaces y manejo de excepciones en C#

Este paquete contiene dos proyectos de consola independientes, desarrollados para .NET 10.

## Estructura

- `Reto-Interfaces/`: interfaz `IMediaPlayer`, clase `MusicPlayer` y pruebas en `Program.cs`.
- `Reto-Excepciones/`: excepción personalizada `EdadInvalidaException` y validación de edad.

## Requisitos

- SDK de .NET 10 instalado.
- Visual Studio Code o cualquier editor compatible.
- Terminal.

Comprueba la instalación con:

```bash
dotnet --version
```

## Ejecutar el reto de interfaces

Desde la carpeta principal:

```bash
cd Reto-Interfaces
dotnet run
```

El programa carga pistas, reproduce, pausa, consulta la pista actual y detiene la reproducción.

## Ejecutar el reto de excepciones

Desde la carpeta principal:

```bash
cd Reto-Excepciones
dotnet run
```

Prueba estos casos por separado:

1. `25` — edad válida.
2. `hola` — debe mostrar `Error: Debes introducir un número válido`.
3. `-1` — debe mostrar `La edad debe estar entre 0 y 120 años`.
4. `121` — debe mostrar `La edad debe estar entre 0 y 120 años`.
5. `0` y `120` — ambos límites son válidos.

En todos los casos debe aparecer `Proceso de validación finalizado`.

## Compilar los proyectos

Dentro de cada carpeta ejecuta:

```bash
dotnet build
```

## Notas

- Cada reto tiene su propio archivo `.csproj`, por lo que se ejecuta y compila de manera independiente.
- La interfaz define el contrato y `MusicPlayer` implementa sus métodos.
- La excepción personalizada hereda de `Exception`.
- `FormatException`, `EdadInvalidaException` y `OverflowException` se gestionan en bloques `catch` separados.
- El bloque `finally` informa el cierre del proceso incluso si ocurre un error.
