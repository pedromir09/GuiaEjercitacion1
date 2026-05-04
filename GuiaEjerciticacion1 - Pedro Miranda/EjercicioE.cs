using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuiaEjerciticacion1___Pedro_Miranda
{
    /*internal class EjercicioE
    {
    }*/
    public abstract class Animal
    {
        public string Nombre { get; private set; }
        public string Especie { get; private set; }

        public Animal(string nombre, string especie)
        {
            Nombre = nombre;
            Especie = especie;
        }
        public abstract string Hablar();

        public virtual void Descripcion()
        {
            Console.WriteLine("Nombre: " + Nombre + ", Especie: " + Especie + ".");
        }
    }
    public interface IVacunable
    {
        bool EstaVacunado { get; }
        void Vacunar(string vacuna);
    }

    public interface IEntrenable
    {
        int NivelEntrenamiento { get; }
        void Entrenar(string ejercicio);
    }

    public class Perro : Animal, IVacunable, IEntrenable
    {
        private bool _estaVacunado;
        private int _nivelEntrenamiento;

        public Perro(string nombre, string especie) : base(nombre, especie)
        {
            _estaVacunado = false;
            _nivelEntrenamiento = 0;
        }

        // devuelve el atributo privado
        public bool EstaVacunado { get { return _estaVacunado; } }

        // marca como vacunado
        public void Vacunar(string vacuna)
        {
            _estaVacunado = true;
            Console.WriteLine(Nombre + " fue vacunado con la " + vacuna);
        }

        // devuelve el nivel de entrenamiento
        public int NivelEntrenamiento { get { return _nivelEntrenamiento; } }

        // sube el nivel y muestra el ejercicio
        public void Entrenar(string ejercicio)
        {
            _nivelEntrenamiento++;
            Console.WriteLine(Nombre + " entrenó: " + ejercicio);
        }

        // implementa el método abstracto del padre
        public override string Hablar()
        {
            return Nombre + " dice: Guau!";
        }
    }

    public class Gato : Animal, IVacunable
    {
        private bool _estaVacunado;

        public Gato(string nombre, string especie) : base(nombre, especie)
        {
            _estaVacunado = false;
        }
        public bool EstaVacunado { get { return _estaVacunado; } }

        // marca como vacunado
        public void Vacunar(string vacuna)
        {
            _estaVacunado = true;
            Console.WriteLine(Nombre + " fue vacunado con la " + vacuna);
        }
        public override string Hablar()
        {
            return Nombre + " dice: Miau!";
        }
    }

    public class Veterinaria
    {
        public string Nombre { get; private set; }
        private List<Animal> _pacientes;

        public Veterinaria(string nombre)
        {
            Nombre = nombre;
            _pacientes = new List<Animal>();
        }

        // agrega un animal a la lista
        public void AgregarAnimal(Animal a)
        {
            _pacientes.Add(a);
        }

        // muestra todos los pacientes
        public void MostrarPacientes()
        {
            foreach (Animal a in _pacientes)
            {
                a.Descripcion();
                Console.WriteLine(a.Hablar());
            }
        }

        // vacuna solo los que implementan IVacunable
        public void VacunarTodos(string vacuna)
        {
            foreach (Animal a in _pacientes)
            {
                if (a is IVacunable)
                {
                    IVacunable v = (IVacunable)a;
                    v.Vacunar(vacuna);
                }
            }
        }
    }
}
