// ============================================================
// PROGRAMA PRINCIPAL — Almacenes Por Ahí
// Este es el punto de entrada de la aplicación.
// Aquí se muestra el menú y se llama a las clases Inventario
// y Producto para realizar cada operación.
// ============================================================

using AlmacenesPorAhi;

// Creamos UNA sola instancia del inventario.
// Todos los productos que agreguemos vivirán aquí mientras
// el programa esté abierto.
Inventario inventario = new Inventario();

// Variable que guardará la opción elegida por el usuario.
string opcion = "";

// ── BUCLE PRINCIPAL ──────────────────────────────────────────
// 'do-while' ejecuta el bloque AL MENOS una vez y luego repite
// mientras la opción no sea "5" (Salir).

do
{
    MostrarMenu();

    // Leemos lo que escribe el usuario. El '?? ""' evita un
    // valor nulo si el usuario solo presiona Enter.
    opcion = Console.ReadLine() ?? "";

    // 'switch' evalúa la opción y ejecuta el bloque correspondiente.
    switch (opcion)
    {
        case "1":
            AgregarProducto();
            break;

        case "2":
            VerTodosLosProductos();
            break;

        case "3":
            BuscarProducto();
            break;

        case "4":
            ActualizarCantidad();
            break;

        case "5":
            Console.WriteLine("\nCerrando el sistema. ¡Hasta luego!");
            break;

        default:
            // Si el usuario escribe algo que no sea 1-5,
            // mostramos un aviso pero NO cerramos el programa.
            MostrarError("Opción no válida. Por favor escribe un número del 1 al 5.");
            break;
    }

} while (opcion != "5");


// ════════════════════════════════════════════════════════════
// MÉTODOS LOCALES
// Los métodos locales son funciones definidas dentro de
// Program.cs. Ayudan a organizar el código por secciones.
// ════════════════════════════════════════════════════════════

// ── Muestra el menú numerado ─────────────────────────────────
void MostrarMenu()
{
    Console.WriteLine();
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║      ALMACENES POR AHÍ               ║");
    Console.WriteLine("║      Sistema de Inventario           ║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine("║  1. Agregar producto                 ║");
    Console.WriteLine("║  2. Ver todos los productos          ║");
    Console.WriteLine("║  3. Buscar producto por nombre       ║");
    Console.WriteLine("║  4. Actualizar cantidad disponible   ║");
    Console.WriteLine("║  5. Salir                            ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.Write("Elige una opción: ");
}

// ── Opción 1: Agregar un producto ────────────────────────────
void AgregarProducto()
{
    Console.WriteLine("\n--- AGREGAR PRODUCTO ---");

    // Pedimos cada dato al usuario con Console.Write (sin salto
    // de línea) para que escriba en la misma línea.

    Console.Write("Nombre  : ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Talla   : ");
    string talla = Console.ReadLine() ?? "";

    Console.Write("Color   : ");
    string color = Console.ReadLine() ?? "";

    // Para el precio usamos decimal.TryParse: intenta convertir
    // el texto a decimal. Si el usuario escribe "abc" devuelve
    // false y precio queda en 0, evitando que el programa explote.
    Console.Write("Precio  : $");
    decimal precio = 0;
    if (!decimal.TryParse(Console.ReadLine(), out precio) || precio < 0)
    {
        MostrarError("Precio inválido. Se registrará como $0.00.");
        precio = 0;
    }

    // Lo mismo con int.TryParse para la cantidad entera.
    Console.Write("Cantidad: ");
    int cantidad = 0;
    if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad < 0)
    {
        MostrarError("Cantidad inválida. Se registrará como 0.");
        cantidad = 0;
    }

    // Validación básica: el nombre no puede estar vacío.
    if (string.IsNullOrWhiteSpace(nombre))
    {
        MostrarError("El nombre no puede estar vacío. Producto no agregado.");
        return;
    }

    // Creamos el objeto Producto con los datos recogidos
    // y lo enviamos al inventario.
    Producto nuevo = new Producto(nombre, talla, color, precio, cantidad);
    inventario.AgregarProducto(nuevo);

    Console.WriteLine($"\n✓ Producto '{nombre}' agregado correctamente.");
}

// ── Opción 2: Ver todos los productos ───────────────────────
void VerTodosLosProductos()
{
    Console.WriteLine("\n--- LISTA DE PRODUCTOS ---");

    List<Producto> todos = inventario.ObtenerTodos();

    if (todos.Count == 0)
    {
        Console.WriteLine("No hay productos registrados aún.");
        return;
    }

    // 'foreach' recorre cada elemento de la lista uno por uno.
    int numero = 1;
    foreach (Producto p in todos)
    {
        Console.WriteLine($"\n[Producto #{numero}]");
        p.Mostrar();   // Llamamos al método Mostrar() de cada producto
        numero++;
    }

    Console.WriteLine($"\nTotal de productos: {todos.Count}");
}

// ── Opción 3: Buscar por nombre ──────────────────────────────
void BuscarProducto()
{
    Console.WriteLine("\n--- BUSCAR PRODUCTO ---");
    Console.Write("Nombre a buscar: ");
    string termino = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(termino))
    {
        MostrarError("Debes escribir algo para buscar.");
        return;
    }

    List<Producto> resultados = inventario.BuscarPorNombre(termino);

    if (resultados.Count == 0)
    {
        Console.WriteLine($"No se encontraron productos con '{termino}'.");
        return;
    }

    Console.WriteLine($"\nResultados para '{termino}':");
    int numero = 1;
    foreach (Producto p in resultados)
    {
        Console.WriteLine($"\n[Resultado #{numero}]");
        p.Mostrar();
        numero++;
    }
}

// ── Opción 4: Actualizar cantidad ────────────────────────────
void ActualizarCantidad()
{
    Console.WriteLine("\n--- ACTUALIZAR CANTIDAD ---");
    Console.Write("Nombre exacto del producto: ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Nueva cantidad disponible : ");
    int nuevaCantidad = 0;
    if (!int.TryParse(Console.ReadLine(), out nuevaCantidad) || nuevaCantidad < 0)
    {
        MostrarError("Cantidad inválida. Debe ser un número entero mayor o igual a cero.");
        return;
    }

    // El método devuelve true si encontró el producto, false si no.
    bool actualizado = inventario.ActualizarCantidad(nombre, nuevaCantidad);

    if (actualizado)
        Console.WriteLine($"\n✓ Cantidad actualizada: '{nombre}' ahora tiene {nuevaCantidad} unidades.");
    else
        MostrarError($"No se encontró ningún producto con el nombre '{nombre}'.");
}

// ── Utilidad: muestra un mensaje de error en rojo ────────────
void MostrarError(string mensaje)
{
    // ConsoleColor.Red cambia el color del texto.
    // Siempre volvemos a White al final para no dejar todo rojo.
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"\n⚠ {mensaje}");
    Console.ResetColor();
}
