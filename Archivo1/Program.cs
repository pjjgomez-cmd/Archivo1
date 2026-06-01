/*Almacernar 10 registros de esrudiantes: nombre, Carrera y promedio*/

using System;
Estudiante[] estudiantes = new Estudiante[10];

int menu()
{
    Console.WriteLine("1. Agregar ");
    Console.WriteLine("2. Mostrar ");
    Console.WriteLine("3. Salir ");
    Console.Write("digita tu opcion : ");
    return int.Parse(Console.ReadLine()!);

}

void pedirDatos()
{
    for( int i = 0; i < 10; i++ )
    {
        Console.Write($" Registro #{i}");
        Console.Write("Nombre: ");
        estudiantes[i].nombre = Console.ReadLine()!;
        Console.Write("Carrera: ");
        estudiantes[i].carrera = Console.ReadLine()!;
        Console.Write("Promedio: ");
        estudiantes[i].promedio = Convert.ToDouble(Console.ReadLine()!);
    }
}

void guardarArchivo()
{
    StreamWriter archivo = new StreamWriter("C:\registro\registro.csv");
    for(int i = 0; i < 10; i++)
    {
        archivo.WriteLine(estudiantes[i].nombre + ";" + estudiantes[i].carrera + ";" + estudiantes[i].promedio);
    }
}

void main()
{
    int opcion;
    do
    {
        opcion = menu();
        switch (opcion)
        {
            case 1:
                pedirDatos();
                break;
            case 2:
                mostrarDatos();
                break;
            case 3:
                guardarArchivo();
                break;
            default:
                Console.WriteLine("Opción no válida");
                break;
        }
    } while (opcion != 3);
}

void mostrarDatos()
{
    for (int i = 0; i < 10; i++)
    {
        Console.WriteLine($"{estudiantes[i].nombre} | {estudiantes[i].carrera} | {estudiantes[i].promedio} ");
    }
}
main();

struct Estudiante
{
    public string nombre;
    public string carrera;
    public double promedio;
}