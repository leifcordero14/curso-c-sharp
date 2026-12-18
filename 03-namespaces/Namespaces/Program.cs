/*
La palabra clave "using" permite importar las clases y diferentes estructuras de un namespace sin tener
que repetir el nombre del namespace.

Detalles a considerar:
  1) Se deben escribir los namespace al principio del archivo.
  2) Al momento de importar un namespace que contenga otro namespace, no se podrá acceder al namespace interno.
  3) Solo se puede acceder a un namespace por cada importación usando "using".
  4) A partir de C# 10 se introdujeron los "global using", permiten importar namespaces para todo el proyecto sin 
     repetir los using en cada archivo.
*/
using Supermercado;
using g = Garaje;

// El nombre del proyecto se usa como namespace raíz.
namespace Namespaces
{
  internal class Program
  {
    static void Main(string[] args)
    {
      g.Carro carro = new g.Carro
      {
        Color = "Rojo"
      };

      Console.WriteLine($"El tamaño del carro es: {carro.Color}");
    }
  }
}

/*
En el caso de que 2 namespace diferentes contengan clases que tengan el mismo nombre 
y se necesite importar ambos namespace, se puede recurrir a los alias.

Sintaxis para un alias:
  using <alias> = <namespace>;
*/