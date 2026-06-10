/*Almacernar 10 registros de esrudiantes: nombre, Carrera y promedio*/

using System;
using System.IO;
Estudiante[] estudiantes = new Estudiante[10];

int menu()
{
    Console.WriteLine("1. Agregar registro ");
    Console.WriteLine("2. Mostrar registro ");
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

int BuscarRegistro(string nombre)
{
    return Array.FindIndex(estudiantes, est => est.nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
}

void eliminarRegistro(string nombre)
{
    int pos = BuscarRegistro(nombre);
    if (pos == -1)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Registro no encontrado");
        Console.ResetColor();
        Console.ReadKey();
        return;

    }

    for(int i = 0; i < estudiantes.Length -1 ; i++)
    {
        estudiantes[i] = estudiantes[i + 1];
    }

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Registro eliminado");
    i--;
    Console.ResetColor();

}


void leerArchivo()
{
    string path = @"C:\registro\registro.csv";
    if (!File.Exists(path))
    {
        Console.WriteLine("Archivo no encontrado");
        return;
    }

    StreamReader sr = new StreamReader(path);
    string? line;
    int i = 0;
    while ((line = sr.ReadLine()) != null && i < estudiantes.Length)
    {
        var parts = line.Split(';');
        if (parts.Length >= 3)
        {
            estudiantes[i].nombre = parts[0];
            estudiantes[i].carrera = parts[1];
            if (double.TryParse(parts[2], out double prom))
                estudiantes[i].promedio = prom;
        }
        i++;
    }
    sr.Close();
    Console.WriteLine("Lectura completada");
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