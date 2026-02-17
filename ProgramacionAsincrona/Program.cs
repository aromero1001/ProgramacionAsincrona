// Agrega await aquí
await MetodoAsincrono();

static async Task<int> MetodoAsincrono()
{
    // Task.Run es más limpio y eficiente
    var task = Task.Run(() => Console.WriteLine("La tarea interna del task 1"));
    var task2 = Task.Run(() => Console.WriteLine("La tarea interna del task 2"));

    await Task.WhenAll(task, task2); // Espera ambas eficientemente

    Console.WriteLine("He terminado la tarea");
    return 0;
}

