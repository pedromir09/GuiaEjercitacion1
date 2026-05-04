namespace GuiaEjerciticacion1___Pedro_Miranda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Program en relacion al EjercicioE:

            // crea veterinaria
            Veterinaria vet = new Veterinaria("VeterinariaMiranda");

            // agrega animales
            vet.AgregarAnimal(new Perro("Max", "Perro"));
            vet.AgregarAnimal(new Gato("Michi", "Gato"));
            vet.AgregarAnimal(new Perro("Firulais", "Perro"));

            // mostrar pacientes
            Console.WriteLine("Pacientes:");
            vet.MostrarPacientes();

            // vacunar
            Console.WriteLine("\nVacunados:");
            vet.VacunarTodos("vacuna Antipulgas.");
        }
    }
}
