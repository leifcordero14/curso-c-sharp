/* 
Un namespace es una colección de clases, interfaces, estructuras y enumeraciones que se organizan bajo un nombre común.
Los namespaces ayudan a evitar conflictos de nombres y permiten organizar el código de manera más clara.

Se puede acceder a una clase dentro de un namespace utilizando su nombre completo, que incluye el nombre del namespace y el nombre de la clase.
Ejemplo: Garaje.Carro o Supermercado.Carro

Detalles a considerar:
  1) Un mismo namespace se puede escribir en varios archivos.
  2) Se puede escribir un namespace dentro de otro namespace, a eso se le llama namespace anidado.
  3) No se recomienda que un miembro del namespace (una clase, interfaz, etc) tenga el mismo nombre que el namespace.
  4) A partir de C# 10, los namespace se pueden escribir sin {}, basta con escribir "namespace <NombreNamespace>;".
  5) La ubicación física del archivo no determina su namespace.
*/

namespace Garaje
{
  public class Carro
  {
    public string Color;
  }

  namespace Pintura 
  { 
    public class Tropical
    {

    }
  }

}

namespace Supermercado
{
  public class Carro
  {
    public string Tamano;
  }
}
