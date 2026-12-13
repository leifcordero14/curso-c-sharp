// El namespace fue eliminado para tener un mayor enfoque en clases y atributos.

internal class Program
{
  static void Main(string[] args)
  {
    /* 
    Sintaxis básica para crear un objeto:
      <tipo de dato> <nombre de variable> = new <nombre de la clase>();
    */

    Persona walterWhite = new Persona();

    // Los atributos son asignados un valor por defecto al crear un objeto.
    // En el caso del atributo Edad al ser int, su valor por defecto es 0.
    Console.WriteLine(walterWhite.Edad);

    // Asignación de valores a los atributos de un objeto
    walterWhite.Nombre = "Walter";
    walterWhite.Apellido = "White";
    walterWhite.Edad = 50;
    walterWhite.NumeroTelefonico = "000-0000-000";
    walterWhite.CuentaBancaria = new CuentaBancaria
    {
      Saldo = 500_000,
      NumeroCuenta = "11111111",
    };

    // Azúcar sintáctica: Sintaxis alternativa para escribir lo mismo pero de forma más limpia y legible.

    // La siguiente definición de la variable walterWhite es azúcar sintáctica:
    //Persona walterWhite = new Persona
    //{
    //  Nombre = "Walter",
    //  Apellido = "White",
    //  Edad = 50,
    //  NumeroTelefonico = "000-0000-000",
    //  CuentaBancaria = new CuentaBancaria
    //  {
    //    Saldo = 500_000,
    //    NumeroCuenta = "11111111",
    //  }
    //};

    Console.WriteLine(walterWhite.Nombre);
    Console.WriteLine(walterWhite.Apellido);
    Console.WriteLine(walterWhite.Edad);
    Console.WriteLine(walterWhite.NumeroTelefonico);
    Console.WriteLine(walterWhite.CuentaBancaria.Saldo);
    Console.WriteLine(walterWhite.CuentaBancaria.NumeroCuenta);

    // Creación de varios objetos adicionales
    Persona jessePinkman, gusFring;

    jessePinkman = new Persona();
    gusFring = new Persona();

    // Variable vs Atributo

    // 1. Pertenencia:
    //    Una variable no pertenece a una clase de forma explícita.
    //    Un atributo sí pertenece a una clase.

    // 2. Dónde se declara:
    //    Una variable se declara dentro de un bloque de código.
    //    Un atributo se declara directamente dentro de la clase.

    // 3. Acceso:
    //    Para acceder al valor de un atributo se usa el punto (.).
    //    Con las variables no se usa el punto.
    //    Ejemplo: persona.Nombre (atributo) / edad (variable)

    // 4. Valor por defecto:
    //    Un atributo recibe un valor por defecto automáticamente al crearse un objeto (0, null, false).
    //    A una variable local se le debe asignar un valor antes de usarse, o el compilador dará error.

    // Es obligatorio colocar el tipo de dato tanto a variables como a atributos porque
    // C# es un lenguaje de tipado estático.
  }
}

