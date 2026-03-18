// ============================================================
// CLASE Producto
// Una "clase" es como una plantilla o molde. Aquí definimos
// qué información tiene cada producto de la tienda y qué
// acciones puede hacer con esa información.
// ============================================================

namespace AlmacenesPorAhi
{
    class Producto
    {
        // ── PROPIEDADES ──────────────────────────────────────
        // Las propiedades son los "campos" o datos del producto.
        // 'string' se usa para texto, 'int' para números enteros,
        // 'decimal' para precios (soporta decimales con precisión).

        public string Nombre { get; set; }
        public string Talla { get; set; }
        public string Color { get; set; }
        public decimal Precio { get; set; }
        public int CantidadDisponible { get; set; }

        // ── CONSTRUCTOR ──────────────────────────────────────
        // El constructor es el método que se llama cuando
        // creamos un nuevo producto con 'new Producto(...)'.
        // Recibe los datos y los guarda en las propiedades.

        public Producto(string nombre, string talla, string color, decimal precio, int cantidad)
        {
            Nombre             = nombre;
            Talla              = talla;
            Color              = color;
            Precio             = precio;
            CantidadDisponible = cantidad;
        }

        // ── MÉTODO Mostrar ───────────────────────────────────
        // Un método es una acción que puede hacer el objeto.
        // Este método imprime los datos del producto en pantalla
        // de forma ordenada usando Console.WriteLine.

        public void Mostrar()
        {
            Console.WriteLine($"  Nombre   : {Nombre}");
            Console.WriteLine($"  Talla    : {Talla}");
            Console.WriteLine($"  Color    : {Color}");
            Console.WriteLine($"  Precio   : ${Precio:F2}");   // F2 = 2 decimales
            Console.WriteLine($"  Cantidad : {CantidadDisponible} unidades");
        }
    }
}
