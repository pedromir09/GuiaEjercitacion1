/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjerciticacion1___Pedro_Miranda
{
    internal class EjercicioB
    {
    }
}*/

// B1. Clase abstracta y polimorfismo (5 pts)
// ¿Qué imprime?: Va a imprimir el Color y Area de la Figura 1 (Circulo) y de la Figura 2 (Cuadrado) usando el metodo Mostrar()

// ¿Qué imprime?:
// Color: rojo Area: 78.5
// Color: azul Area: 16

// Explicá por qué: Imprime esto porque Mostrar() llama a Area(), y cada clase tiene su propio Area() con override.

// B2. Lista polimórfica con interfaz (5 pts)
// ¿Qué imprime?: Va a imprimir los Nombres de los Animales y sus Sonidos (Metodo de la Interfaz - HacerSonido)

// ¿Qué imprime?:
// Rex dice: Guau!
// Misi dice: Miau!
// Bobi dice: Guau!

// ¿Podría existir un objeto Animal en la lista? ¿Por qué?: No podira, porque la lista es List<ISonido> y Animal no implementa esa interfaz, solo Perro y Gato.

// B3. virtual y override — polimorfismo de herencia
// ¿Qué imprime?: Imprime las 3 Marcas de los Vehiculos (Vehiculo, Auto y Auto Electrico) cada uno con su Tipo de Motor.

// ¿Qué imprime?:
// Ford: nafta
// Toyota: diesel
// Tesla: electrico

// ¿Qué pasaría si quitás override de Auto.TipoMotor()?: Al quitar el override, v2 es de tipo Vehiculo, entonces ejecutaria el TipoMotor() del padre y mostraría "Toyota: nafta"
