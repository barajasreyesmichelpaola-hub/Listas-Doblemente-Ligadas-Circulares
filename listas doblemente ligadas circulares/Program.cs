using System.Text;

namespace Listas_Doblemente_Ligadas_Circulares
{
    internal class Program
    {
        static void Main(string[] args)
        {


namespace ListasSimplementeLigadas
    {
        internal class Nodo
        {
            public string Dato { get; set; }
            public Nodo? Siguiente { get; set; }
            public Nodo? Anterior { get; set; }

            public Nodo()
            {
                Dato = "";
                Siguiente = null;
                Anterior = null;
            }

            public Nodo(string dato)
            {
                Dato = dato;
                Siguiente = null;
                Anterior = null;
            }
        }
    } 
    
using System.Text;

namespace ListasSimplementeLigadas
    {
        internal class Lista
        {
            private Nodo? _nodoInicial;

            public Lista()
            {
                _nodoInicial = null;
            }

            // Agregar un dato
            public void Agregar(string dato)
            {
                Nodo nodoNuevo = new Nodo(dato);

                if (_nodoInicial == null)
                {
                    _nodoInicial = nodoNuevo;
                    nodoNuevo.Siguiente = nodoNuevo;
                    nodoNuevo.Anterior = nodoNuevo;
                }
                else
                {
                    Nodo ultimo = _nodoInicial.Anterior!;

                    ultimo.Siguiente = nodoNuevo;
                    nodoNuevo.Anterior = ultimo;

                    nodoNuevo.Siguiente = _nodoInicial;
                    _nodoInicial.Anterior = nodoNuevo;
                }
            }

            // Obtener datos hacia adelante
            public string ObtenerDatos()
            {
                StringBuilder datos = new StringBuilder();

                if (_nodoInicial == null)
                    return "La lista esta vacia.";

                Nodo nodoActual = _nodoInicial;

                do
                {
                    datos.AppendLine(nodoActual.Dato);
                    nodoActual = nodoActual.Siguiente!;
                }
                while (nodoActual != _nodoInicial);

                return datos.ToString();
            }

            // Obtener datos hacia atras
            public string ObtenerDatosAtras()
            {
                StringBuilder datos = new StringBuilder();

                if (_nodoInicial == null)
                    return "La lista esta vacia.";

                Nodo nodoActual = _nodoInicial.Anterior!;

                do
                {
                    datos.AppendLine(nodoActual.Dato);
                    nodoActual = nodoActual.Anterior!;
                }
                while (nodoActual != _nodoInicial.Anterior);

                return datos.ToString();
            }

            // Buscar un dato
            public Nodo? Buscar(string dato)
            {
                if (_nodoInicial == null)
                    return null;

                Nodo nodoActual = _nodoInicial;

                do
                {
                    if (nodoActual.Dato == dato)
                    {
                        return nodoActual;
                    }

                    nodoActual = nodoActual.Siguiente!;
                }
                while (nodoActual != _nodoInicial);

                return null;
            }

            // Eliminar un dato
            public void Eliminar(string dato)
            {
                Nodo? nodoActual = Buscar(dato);

                if (nodoActual == null)
                {
                    Console.WriteLine("Dato no encontrado.");
                    return;
                }

                if (nodoActual.Siguiente == nodoActual)
                {
                    _nodoInicial = null;
                }
                else
                {
                    nodoActual.Anterior!.Siguiente = nodoActual.Siguiente;
                    nodoActual.Siguiente!.Anterior = nodoActual.Anterior;

                    if (nodoActual == _nodoInicial)
                    {
                        _nodoInicial = nodoActual.Siguiente;
                    }
                }

                Console.WriteLine("Dato eliminado correctamente.");
            }
        }
    }

    namespace ListasSimplementeLigadas
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Lista lista = new Lista();
                int opcion;
                string dato;

                do
                {
                    Console.WriteLine("\nLISTA DOBLEMENTE LIGADA CIRCULAR");
                    Console.WriteLine("1. Agregar dato");
                    Console.WriteLine("2. Mostrar datos hacia adelante");
                    Console.WriteLine("3. Mostrar datos hacia atras");
                    Console.WriteLine("4. Buscar dato");
                    Console.WriteLine("5. Eliminar dato");
                    Console.WriteLine("6. Salir");
                    Console.Write("Selecciona una opcion: ");

                    opcion = Convert.ToInt32(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            Console.Write("Ingresa un dato: ");
                            dato = Console.ReadLine() ?? "";
                            lista.Agregar(dato);
                            Console.WriteLine("Dato agregado.");
                            break;

                        case 2:
                            Console.WriteLine("\nDatos hacia adelante:");
                            Console.WriteLine(lista.ObtenerDatos());
                            break;

                        case 3:
                            Console.WriteLine("\nDatos hacia atras:");
                            Console.WriteLine(lista.ObtenerDatosAtras());
                            break;

                        case 4:
                            Console.Write("Dato que deseas buscar: ");
                            dato = Console.ReadLine() ?? "";

                            Nodo? resultado = lista.Buscar(dato);

                            if (resultado != null)
                                Console.WriteLine("Dato encontrado: " + resultado.Dato);
                            else
                                Console.WriteLine("Dato no encontrado.");

                            break;

                        case 5:
                            Console.Write("Dato que deseas eliminar: ");
                            dato = Console.ReadLine() ?? "";
                            lista.Eliminar(dato);
                            break;

                        case 6:
                            Console.WriteLine("Programa terminado.");
                            break;

                        default:
                            Console.WriteLine("Opcion incorrecta.");
                            break;
                    }

                } while (opcion != 6);
            }
        }
    }

