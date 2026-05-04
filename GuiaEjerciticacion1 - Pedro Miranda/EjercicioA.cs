/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjerciticacion1___Pedro_Miranda
{
    internal class EjercicioA
    {
    }
}*/

// ============================================
// SECCIÓN A — Pregunta A1. Modificadores de acceso (2 pts)
// ¿Cuál es la diferencia principal entre private y protected?
// Respuesta: a) private solo es accesible dentro de la clase; protected también es accesible en las subclases.
// ============================================

// ============================================
// SECCIÓN A — Pregunta A2. Clase abstracta sin implementación (2 pts)
// ¿Qué ocurre si una clase concreta hereda de una clase abstracta y NO implementa todos sus métodos abstractos?
// Respuesta: c) La subclase también debe declararse como abstract, o el compilador da error.
// ============================================

// ============================================
// SECCIÓN A — Pregunta A3. Herencia en C# (2 pts)
// ¿Cuántas clases puede heredar una clase en C# mediante : NombreClase?
// Respuesta: c) Solo una clase base (herencia simple).
// ============================================

// ============================================
// SECCIÓN A — Pregunta A4. virtual vs abstract (2 pts)
// ¿Cuál es la diferencia entre un método virtual y uno abstract?
// Respuesta: a) virtual tiene implementación y permite override; abstract no tiene cuerpo y lo exige.
// ============================================

// ============================================
// SECCIÓN A — Pregunta A5. Interfaces múltiples (2 pts)
// ¿Cuántas interfaces puede implementar una clase en C#?
// Respuesta: c) Ilimitadas — una clase puede firmar tantos contratos como necesite.
// ============================================

// ============================================
// SECCIÓN A — Pregunta A6. Operador is (2 pts)
// ¿Qué hace exactamente el operador is en C#?
// Respuesta: b) Verifica si un objeto es de cierto tipo o implementa una interfaz en tiempo de ejecución.
// ============================================

// ============================================
// SECCIÓN A — Pregunta A7. Instanciar clase abstracta (2 pts)
// ¿Qué sucede si intentás escribir new Vehiculo() siendo Vehiculo una clase abstracta?
// Respuesta: d) Error de compilación — las clases abstractas no pueden instanciarse directamente.
// ============================================

// ============================================
// SECCIÓN A — Pregunta A8. Polimorfismo en acción (2 pts)
// Qué método Presentarse() ejecuta el siguiente código si Alumno hereda de Persona con override?
// Persona p = new Alumno("Lucía", 21);
// p.Presentarse();
// Respuesta: b) El de Alumno, porque el objeto real en memoria es un Alumno.
// ============================================

// ============================================
// SECCIÓN A — Pregunta A9. Encapsulamiento (2 pts)
// Una clase tiene un campo declarado como private int edad. ¿Cuál de estas afirmaciones es CORRECTA?
// Respuesta: b) Solo la misma clase puede acceder a edad directamente.
// ============================================

// ============================================
// SECCIÓN A — Pregunta A10. Constructor con : base() (2 pts)
// ¿Qué hace : base(nombre, edad) en el constructor de una subclase?
// Respuesta: c) Llama al constructor de la clase padre pasando los parámetros, antes de ejecutar el cuerpo del constructor hijo.
// ============================================