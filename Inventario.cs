// ============================================================
// CLASE Inventario
// Esta clase se encarga de ADMINISTRAR la lista de productos.
// Piensa en ella como el "empleado de bodega" que sabe cómo
// agregar, buscar y modificar los productos del sistema.
// ============================================================

namespace AlmacenesPorAhi
{
    class Inventario
    {
        // ── LISTA DE PRODUCTOS ───────────────────────────────
        // List<Producto> es una colección dinámica: puede crecer
        // o achicarse. Es como un arreglo flexible.
        // El guión bajo '_' es una convención para campos privados.

        private List<Producto> _productos = new List<Producto>();

        // ── AGREGAR PRODUCTO ─────────────────────────────────
        // Recibe un objeto Producto ya construido y lo añade
        // al final de la lista.

        public void AgregarProducto(Producto producto)
        {
            _productos.Add(producto);
        }

        // ── OBTENER TODOS ────────────────────────────────────
        // Devuelve la lista completa. Desde Program.cs la
        // recorremos con un 'foreach' para mostrar cada uno.

        public List<Producto> ObtenerTodos()
        {
            return _productos;
        }

        // ── BUSCAR POR NOMBRE ────────────────────────────────
        // Devuelve una lista con los productos cuyo nombre
        // contenga el texto buscado. Usa 'Contains' para buscar
        // aunque el texto sea parcial (ej. "cam" encuentra "Camisa").
        // 'OrdinalIgnoreCase' hace que no importe si hay mayúsculas.

        public List<Producto> BuscarPorNombre(string nombre)
        {
            return _productos
                .Where(p => p.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // ── ACTUALIZAR CANTIDAD ──────────────────────────────
        // Busca un producto por nombre exacto (sin importar
        // mayúsculas) y le cambia la cantidad disponible.
        // Devuelve 'true' si lo encontró y actualizó,
        // 'false' si no existe ningún producto con ese nombre.

        public bool ActualizarCantidad(string nombre, int nuevaCantidad)
        {
            Producto? encontrado = _productos
                .FirstOrDefault(p => p.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (encontrado == null)
                return false;   // No se encontró el producto

            encontrado.CantidadDisponible = nuevaCantidad;
            return true;        // Actualización exitosa
        }
    }
}
