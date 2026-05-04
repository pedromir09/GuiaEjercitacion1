/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjerciticacion1___Pedro_Miranda
{
    internal class EjercicioC
    {
    }
}*/

// C1
// ¿Cuál es el error?: La clase Forma al ser una clase abstracta y Rectangulo heredar de ella , al usar un metodo abstract del padre - Calcular() - se debe usar override.
// ¿Cómo se corrige?:
// public override double Calcular()
// {
//     return Ancho * Alto;
// }

// C2
// ¿Cuál es el error?: La clase CuentaCorriente hereda de CuentaBancaria y saldo es private en CuentaBancaria por lo que CuentaCorriente no puede acceder a el directamente.
// ¿Cómo se corrige? (hay más de una forma válida):
// Cambiar el atributo de saldo private por protected en CuentaBancaria:
// protected decimal saldo;
// Al ser protected las subclases puede acceder.

// C3
// ¿Cuál es el error?: La clase Documento al implementar la interfaz IGuardable, no esta declarando todos sus metodos.
// ¿Qué necesita agregar Documento para compilar?: Le falta agregar los metodos Cargar() y EstaGuardado() declarados en la Interface.
