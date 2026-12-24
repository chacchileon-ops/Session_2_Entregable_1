Console.WriteLine("== Cola de Atencion ==");

Queue<string> cola = new Queue<string>();

bool continuar = true;

while (continuar)
{

    Console.WriteLine("1. Registrar persona en cola");
    Console.WriteLine("2. Atender al primero");
    Console.WriteLine("3. Mostrar cantidad de pendientes");
    Console.WriteLine("4. Mostrar siguiente persona");
    Console.Write("selecciona una opcion: ");

    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1": RegistrarPersona(cola); break;
        case "2": AtenderPrimero(cola); break;
        case "3": MostrarPendientes(cola); break;
        case "4": MostrarSiguiente(cola); break;

        default:
            Console.WriteLine("Ingresa una opcion valida");
            break;
    }

    Console.WriteLine();
    Console.Write("Deseas continuar? (s/n): ");
    string respuesta = Console.ReadLine();
    continuar = respuesta?.ToLower() == "s";
    Console.WriteLine();
}

static void RegistrarPersona(Queue<string> cola)
{
    Console.Write("Nombre de la persona: ");
    string persona = (Console.ReadLine() ?? "").Trim();

    if (string.IsNullOrWhiteSpace(persona))
    {
        Console.WriteLine("El nombre no puede estar vacío.");
        return;
    }

    cola.Enqueue(persona);     
    Console.WriteLine("Registrado: " + persona);
}

static void AtenderPrimero(Queue<string> cola)
{
    if (cola.Count == 0)
    {
        Console.WriteLine("No hay personas en la cola.");
        return;
    }

    string atendida = cola.Dequeue();  
    Console.WriteLine("Atendiendo a: " + atendida);
}

static void MostrarPendientes(Queue<string> cola)
{
    Console.WriteLine("Personas pendientes: " + cola.Count);
}

static void MostrarSiguiente(Queue<string> cola)
{
    if (cola.Count == 0)
    {
        Console.WriteLine("No hay personas en la cola.");
        return;
    }

    string siguiente = cola.Peek(); 
    Console.WriteLine("Siguiente en ser atendido: " + siguiente);
}