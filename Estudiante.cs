using System;  
// Importado system para usar Console

public class Estudiante  
//Clase Estudiante que sirve como molde para crear objetos
{
    //ATRIBUTOS DEL OBJETO: Guardan la información del estudiante
    public int ID { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Direccion { get; set; }

    // Array de teléfonos del estudiante que permite guardar varios números
    public string[] Telefonos { get; set; } 

    // CONSTRUCTOR DE LA CLASE
    // Se ejecuta cuando se crea el objeto y recibe los datos y el array de teléfonos.
    public Estudiante(int id, string nombres, string apellidos, string direccion, string[] telefonos)
    {
        //Se asigna valores al objeto.
        this.ID = id;
        this.Nombres = nombres;
        this.Apellidos = apellidos;
        this.Direccion = direccion;
        this.Telefonos = telefonos; // Aquí guarda el array en el objeto
    }

    //MÉTODO DEL OBJETO que muestra la información del estudiante
    public void MostrarInformacion()
    {
        Console.WriteLine("\n--- Registro de Estudiante ---");
        Console.WriteLine($"ID: {this.ID}");
        Console.WriteLine($"Nombre Completo: {this.Nombres} {this.Apellidos}");
        Console.WriteLine($"Dirección: {this.Direccion}");
        
        Console.WriteLine("\nTeléfonos:");

        // Recorrido del array de teléfonos y en el ciclo for usa los índices del array
        for (int i = 0; i < this.Telefonos.Length; i++)
        {
            Console.WriteLine($"  Contacto #{i + 1}: {this.Telefonos[i]}");
        }

        Console.WriteLine("------------------------------");
    }
}