using System;
using System.Collections.Generic;

class Program
{
    static Stack<int> pila = new Stack<int>();
    static Queue<int> cola = new Queue<int>();
    static LinkedList<int> lista = new LinkedList<int>();

    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("MENU PRINCIPAL");
            Console.WriteLine("1. Pila");
            Console.WriteLine("2. Cola");
            Console.WriteLine("3. Lista enlazada");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    MenuPila();
                    break;

                case 2:
                    MenuCola();
                    break;

                case 3:
                    MenuLista();
                    break;
            }

        } while (opcion != 4);
    }

    static void MenuPila()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("MENU PILA");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Eliminar");
            Console.WriteLine("3. Mostrar");
            Console.WriteLine("4. Regresar");
            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese un valor: ");
                    pila.Push(int.Parse(Console.ReadLine()));
                    break;

                case 2:
                    if (pila.Count > 0)
                        Console.WriteLine("Elemento eliminado: " + pila.Pop());
                    else
                        Console.WriteLine("La pila está vacía");
                    Console.ReadKey();
                    break;

                case 3:
                    Console.WriteLine("Elementos de la pila:");
                    foreach (int n in pila)
                        Console.WriteLine(n);
                    Console.ReadKey();
                    break;
            }

        } while (opcion != 4);
    }

    static void MenuCola()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("MENU COLA");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Eliminar");
            Console.WriteLine("3. Mostrar");
            Console.WriteLine("4. Regresar");
            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese un valor: ");
                    cola.Enqueue(int.Parse(Console.ReadLine()));
                    break;

                case 2:
                    if (cola.Count > 0)
                        Console.WriteLine("Elemento eliminado: " + cola.Dequeue());
                    else
                        Console.WriteLine("La cola está vacía");
                    Console.ReadKey();
                    break;

                case 3:
                    Console.WriteLine("Elementos de la cola:");
                    foreach (int n in cola)
                        Console.WriteLine(n);
                    Console.ReadKey();
                    break;
            }

        } while (opcion != 4);
    }

    static void MenuLista()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("MENU LISTA ENLAZADA");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Eliminar primero");
            Console.WriteLine("3. Mostrar");
            Console.WriteLine("4. Regresar");
            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese un valor: ");
                    lista.AddLast(int.Parse(Console.ReadLine()));
                    break;

                case 2:
                    if (lista.Count > 0)
                    {
                        Console.WriteLine("Elemento eliminado: " + lista.First.Value);
                        lista.RemoveFirst();
                    }
                    else
                        Console.WriteLine("La lista está vacía");
                    Console.ReadKey();
                    break;

                case 3:
                    Console.WriteLine("Elementos de la lista:");
                    foreach (int n in lista)
                        Console.WriteLine(n);
                    Console.ReadKey();
                    break;
            }

        } while (opcion != 4);
    }
}
