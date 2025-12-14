using System; 

// Creamos un array de tipo string que guarda 3 números de contacto
string[] numerosContacto = new string[3]; 

// Asignamos valores al array usando índices
numerosContacto[0] = "0991234567"; // Posición 0
numerosContacto[1] = "0987654321"; // Posición 1
numerosContacto[2] = "0971112233"; // Posición 2

// Creamos un objeto de la clase Estudiante que recibe los datos y el array.
Estudiante nuevoEstudiante = new Estudiante(
    id: 101,  // Identificador del estudiante
    nombres: "Ana Josefa",  // Nombres
    apellidos: "Gomez Castro",  // Apellidos
    direccion: "Av. Las Americas 123",  // Dirección
    telefonos: numerosContacto  // Array de teléfonos
);

// Usamos el método del objeto que muestra la información del estudiante
nuevoEstudiante.MostrarInformacion();

//pausa final
Console.ReadKey();