/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjerciticacion1___Pedro_Miranda
{
    internal class EjercicioD
    {
    }
}*/

//D1.
//Completá los blancos para que el código defina correctamente una clase Persona y una subclase Estudiante con herencia, encapsulamiento y polimorfismo.

/*public class Persona
{
    public string Nombre { get; private set; }
    public int Edad { get; private set; }
    public Persona(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }
    public virtual void Saludar()
    {
        Console.WriteLine("Hola, soy " + Nombre + ", tengo " + Edad + " años.");
    }
}
public class Estudiante : Persona
{
    public string Carrera { get; private set; }
    public Estudiante(string nombre, int edad, string carrera) : base(nombre, edad)
    {
        Carrera = carrera;
    }
    public override void Saludar()
    {
        Console.WriteLine("Soy " + Nombre + ", estudiante de " + Carrera + ".");
    }
}*/

//D2. (10 pts)
//Completá los blancos para definir una interfaz ICalculable y su implementación en la clase Circulo.

/*public interface ICalculable
{
    double Calcular();
    string Descripcion();
}
public class Circulo : ICalculable
{
    public double Radio { get; private set; }
    public Circulo(double radio) { Radio = radio; }
    public double Calcular()
    {
    return 3.14 * Radio * Radio;
    }
    public string Descripcion()
    {
        return "Circulo de radio " + Radio;
    }
}*/

// En Program.cs:
//ICalculable figura = new Circulo(5);
//Console.WriteLine(figura.Descripcion() + " Area: " + figura.Calcular());
