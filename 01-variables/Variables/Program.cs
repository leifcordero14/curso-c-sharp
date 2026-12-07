namespace Variables
{
  internal class Program
  {
    // El método Main es el punto de entrada principal de la aplicación.
    // Debe empezar con una letra mayúscula y ser un método estático.
    static void Main(string[] args)
    {
      // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/built-in-types
      // Sintaxis básica: <tipo> <nombreVariable> = <valor>;
      int edad = 30;
      double altura = 1.75;
      decimal precio = 19.99m;
      bool activo = true;
      char letra = 'A';
      string nombre = "Ana";

      // REGLAS PARA NOMBRAR VARIABLES:
      // 1. Deben empezar con una letra o un guión bajo, no puede empezar con un número.
      // 2. No pueden contener espacios ni caracteres especiales.
      // 3. No pueden ser palabras reservadas del lenguaje, como "int", "string", etc.
      // 4. C# distingue entre mayúsculas y minúsculas, por lo que "edad" y "Edad" serían variables diferentes.
    }
  }
}
