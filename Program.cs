Console.WriteLine("=== Ejercicio: Interfaces (POO en C#) ===\n");

Telefono tel = new Telefono("Samsung", "Galaxy S23", false);
Laptop lap = new Laptop("Dell", "XPS 15", 75, false);

Console.WriteLine("— Estado inicial —");
tel.MostrarEstado();
lap.MostrarEstado();

Console.WriteLine("\n— Acciones: ENCENDER —");
tel.Encender();
lap.Encender();
tel.MostrarEstado();
lap.MostrarEstado();

Console.WriteLine("\n— Acciones: APAGAR —");
tel.Apagar();
lap.Apagar();
tel.MostrarEstado();
lap.MostrarEstado();

Console.WriteLine("\n=== Fin de la demostración ===");
