// El namespace fue eliminado para tener un mayor enfoque en clases y atributos

/* 
Sintaxis de una clase:
  <modificador de acceso> <modificador> class <nombre de clase>
  {

  }

OJO: Las llaves son necesarias

Palabras clave que puede tomar <modificador de acceso>: public, internal
Palabras clave que puede tomar <modificador>: static, sealed, abstract, partial

OJO: Tanto <modificador de acceso> como <modificador> son opcionales
*/

public class Persona
{
  /* 
  Un atributo es una variable definida en una clase para ser usada en un objeto
  Un atributo puede tener cualquier tipo de dato, incluyendo el tipo de otros objetos
  
  Sintaxis de un atributo: 
    <modificador de acceso> <modificador> <tipo> <nombre de atributo>;

  OJO: Tanto <modificador de acceso> como <modificador> son opcionales
  */
  public static int CantidadPersonas;
  public string Nombre;
  public string Apellido;
  public int Edad;
  public string NumeroTelefonico;
  public CuentaBancaria CuentaBancaria;
}

/*
Significado de modificadores de acceso de clase:
  1) public: La clase puede ser usada en otros proyectos
  2) internal: La clase solo se puede usar en el proyecto donde dicha clase existe

Significado de modificadores de acceso de atributos:
  1) public: El atributo se puede utilizar fuera de la clase
  2) private: El atributo solo se puede utilizar dentro de la clase
  3) protected: El atributo solo se puede utilizar dentro de la clase y las clases que hereden de ella tienen acceso también

Significado de modificadores de atributos:
  1) static: El atributo se accede a través de la clase, no del objeto

NOTA: Los demás modificadoress de atributos como abstract y sealed se explicarán más adelante.
*/