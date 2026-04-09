
using System;

namespace AgendaContactos
{
    // ─────────────────────────────────────────────
    // CLASE: Contacto
    // Representa la información de un contacto.
    // ─────────────────────────────────────────────
    class Contacto
    {
        // Propiedades del contacto
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        /// <summary>
        /// Constructor: inicializa un contacto con sus datos personales.
        /// </summary>
        public Contacto(string nombre, string telefono, string correo)
        {
            Nombre = nombre;
            Telefono = telefono;
            Correo = correo;
        }

        /// <summary>
        /// Representación legible del contacto para impresión en consola.
        /// </summary>
        public override string ToString()
        {
            return $"  Nombre  : {Nombre}\n" +
                   $"  Teléfono: {Telefono}\n" +
                   $"  Correo  : {Correo}";
        }
    }


    // ─────────────────────────────────────────────
    // CLASE: Nodo
    // Unidad básica de la lista enlazada.
    // Contiene un Contacto y un puntero al siguiente nodo.
    // ─────────────────────────────────────────────
    class Nodo
    {
        public Contacto Contacto { get; set; }   // Dato útil almacenado en el nodo
        public Nodo? Siguiente { get; set; }   // Puntero al siguiente nodo (null = fin de lista)

        /// <summary>
        /// Constructor: inicializa el nodo con un contacto y sin sucesor.
        /// </summary>
        public Nodo(Contacto contacto)
        {
            Contacto = contacto;
            Siguiente = null;       // Por defecto no hay nodo siguiente
        }
    }


    // ─────────────────────────────────────────────
    // CLASE: ListaEnlazadaAgenda
    // Gestiona la agenda usando una lista simplemente enlazada.
    // ─────────────────────────────────────────────
    class ListaEnlazadaAgenda
    {
        private Nodo? cabeza;   // Puntero al primer nodo de la lista
        private int tamanio;  // Contador de contactos almacenados

        /// <summary>
        /// Constructor: inicializa la lista vacía.
        /// </summary>
        public ListaEnlazadaAgenda()
        {
            cabeza = null;
            tamanio = 0;
        }

        // ──────────────────────────────────────────
        // MÉTODO: AgregarContacto
        // Inserta un nuevo contacto al FINAL de la lista.
        // Complejidad: O(n) — recorre hasta el último nodo.
        // ──────────────────────────────────────────
        /// <summary>
        /// Crea un nuevo contacto y lo agrega al final de la lista.
        /// </summary>
        public void AgregarContacto(string nombre, string telefono, string correo)
        {
            // 1. Crear el objeto Contacto con los datos recibidos
            Contacto nuevoContacto = new Contacto(nombre, telefono, correo);

            // 2. Envolver el contacto en un Nodo
            Nodo nuevoNodo = new Nodo(nuevoContacto);

            // 3. Caso especial: lista vacía → el nuevo nodo es la cabeza
            if (cabeza == null)
            {
                cabeza = nuevoNodo;
            }
            else
            {
                // 4. Recorrer la lista hasta llegar al último nodo
                Nodo actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }

                // 5. Enlazar el último nodo con el nuevo
                actual.Siguiente = nuevoNodo;
            }

            tamanio++;
            Console.WriteLine($"✔ Contacto '{nombre}' agregado correctamente.");
        }

        // ──────────────────────────────────────────
        // MÉTODO: EliminarContacto
        // Busca y elimina un contacto por nombre (sin distinguir mayúsculas).
        // Complejidad: O(n) — recorre la lista en el peor caso.
        // ──────────────────────────────────────────
        /// <summary>
        /// Elimina el primer contacto cuyo nombre coincida.
        /// </summary>
        /// <returns>true si se eliminó, false si no se encontró.</returns>
        public bool EliminarContacto(string nombre)
        {
            // Caso 1: Lista vacía → no hay nada que eliminar
            if (cabeza == null)
            {
                Console.WriteLine("⚠ La agenda está vacía.");
                return false;
            }

            // Caso 2: El contacto a eliminar está en la CABEZA
            if (cabeza.Contacto.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
            {
                cabeza = cabeza.Siguiente;   // La cabeza apunta ahora al segundo nodo
                tamanio--;
                Console.WriteLine($"✔ Contacto '{nombre}' eliminado correctamente.");
                return true;
            }

            // Caso 3: Buscar el contacto en el resto de la lista.
            // Se mantiene referencia al nodo ANTERIOR para poder reenlazar.
            Nodo anterior = cabeza;
            Nodo actual = cabeza.Siguiente;

            while (actual != null)
            {
                if (actual.Contacto.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    // Saltar el nodo actual: el anterior apunta al que sigue del actual
                    anterior.Siguiente = actual.Siguiente;
                    tamanio--;
                    Console.WriteLine($"✔ Contacto '{nombre}' eliminado correctamente.");
                    return true;
                }

                // Avanzar ambos punteros
                anterior = actual;
                actual = actual.Siguiente;
            }

            // Caso 4: No se encontró el contacto
            Console.WriteLine($"✘ No se encontró ningún contacto con el nombre '{nombre}'.");
            return false;
        }

        // ──────────────────────────────────────────
        // MÉTODO: MostrarContactos
        // Recorre y muestra todos los contactos de la lista.
        // Complejidad: O(n).
        // ──────────────────────────────────────────
        /// <summary>
        /// Imprime todos los contactos almacenados en la agenda.
        /// </summary>
        public void MostrarContactos()
        {
            if (cabeza == null)
            {
                Console.WriteLine("⚠ La agenda no tiene contactos registrados.");
                return;
            }

            Console.WriteLine($"\n{"═",0}{"",0}".PadRight(40, '═'));
            Console.WriteLine($"  AGENDA DE CONTACTOS ({tamanio} contacto(s))");
            Console.WriteLine(new string('═', 40));

            Nodo actual = cabeza;
            int numero = 1;

            // Recorrer cada nodo hasta llegar al final (null)
            while (actual != null)
            {
                Console.WriteLine($"\n[{numero}]");
                Console.WriteLine(actual.Contacto);       // Llama a ToString() de Contacto
                Console.WriteLine(new string('─', 40));

                actual = actual.Siguiente;                 // Avanzar al siguiente nodo
                numero++;
            }
        }

        // ──────────────────────────────────────────
        // MÉTODO: BuscarContacto (extra)
        // Retorna un contacto si existe, sin eliminarlo.
        // Complejidad: O(n).
        // ──────────────────────────────────────────
        /// <summary>
        /// Busca un contacto por nombre y lo retorna si existe.
        /// </summary>
        /// <returns>El Contacto encontrado, o null si no existe.</returns>
        public Contacto? BuscarContacto(string nombre)
        {
            Nodo actual = cabeza;

            while (actual != null)
            {
                if (actual.Contacto.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    return actual.Contacto;   // Contacto encontrado
                }
                actual = actual.Siguiente;
            }

            return null;   // No encontrado
        }
    }


    // ============================================================
    // PROGRAMA PRINCIPAL - Demostración del funcionamiento
    // ============================================================
    class Program
    {
        static void Main(string[] args)
        {
            // Crear una nueva agenda vacía
            ListaEnlazadaAgenda agenda = new ListaEnlazadaAgenda();

            Console.WriteLine("\n" + new string('═', 40));
            Console.WriteLine("  DEMO: AGENDA DE CONTACTOS");
            Console.WriteLine(new string('═', 40));

            // ── Agregar contactos ──
            Console.WriteLine("\n📋 Agregando contactos...\n");
            agenda.AgregarContacto("Ana López", "809-555-1010", "ana.lopez@email.com");
            agenda.AgregarContacto("Carlos Ruiz", "829-555-2020", "c.ruiz@correo.com");
            agenda.AgregarContacto("María Torres", "849-555-3030", "mtorres@mail.com");
            agenda.AgregarContacto("Luis Pérez", "809-555-4040", "lperez@empresa.com");

            // ── Mostrar todos los contactos ──
            agenda.MostrarContactos();

            // ── Eliminar un contacto existente ──
            Console.WriteLine("\n🗑 Eliminando a 'Carlos Ruiz'...\n");
            agenda.EliminarContacto("Carlos Ruiz");

            // ── Intentar eliminar uno que no existe ──
            Console.WriteLine("\n🗑 Intentando eliminar a 'Pedro Gómez'...\n");
            agenda.EliminarContacto("Pedro Gómez");

            // ── Mostrar la agenda actualizada ──
            agenda.MostrarContactos();

            // ── Buscar un contacto ──
            Console.WriteLine("\n🔍 Buscando a 'María Torres'...");
            Contacto? encontrado = agenda.BuscarContacto("María Torres");

            if (encontrado != null)
                Console.WriteLine($"\nContacto encontrado:\n{encontrado}");
            else
                Console.WriteLine("No encontrado.");

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}