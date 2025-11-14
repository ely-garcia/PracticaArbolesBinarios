// See https://aka.ms/new-console-template for more information
using System;

class Nodo
{
    public int Valor;
    public Nodo Izquierdo, Derecho;

    public Nodo(int valor)
    {
        Valor = valor;
        Izquierdo = null;
        Derecho = null;
    }
}

class ArbolBinario
{
    public Nodo Raiz;

    // Pedimos los valores al usuario para armar el arbol manualmente
    public Nodo Insertar(Nodo nodo, int valor)
    {
        if (nodo == null)
            return new Nodo(valor);

        Console.WriteLine($"¿Insertar {valor} a la izquierda (I) o derecha (D) de {nodo.Valor}?");
        char dir = char.Parse(Console.ReadLine().ToUpper());

        if (dir == 'I')
            nodo.Izquierdo = Insertar(nodo.Izquierdo, valor);
        else
            nodo.Derecho = Insertar(nodo.Derecho, valor);

        return nodo;
    }

    //Contar pares e impares

    public void ContarParesImpares(Nodo nodo, ref int pares, ref int impares)
    {
        if (nodo == null) return;

        if (nodo.Valor % 2 == 0)
            pares++;
        else
            impares++;

        ContarParesImpares(nodo.Izquierdo, ref pares, ref impares);
        ContarParesImpares(nodo.Derecho, ref pares, ref impares);
    }
}

class Program
{
    static void Main()
    {
        ArbolBinario arbol = new ArbolBinario();

        // Construcción del árbol
        Console.WriteLine("Ingrese el valor de la raíz: ");
        arbol.Raiz = new Nodo(int.Parse(Console.ReadLine()));

        Console.WriteLine("¿Cuántos nodos adicionales desea ingresar?");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Ingrese el valor del nodo #{i + 1}:");
            int valor = int.Parse(Console.ReadLine());
            arbol.Raiz = arbol.Insertar(arbol.Raiz, valor);
        }

        //Seccion donde contamos pares e impares

        int pares = 0, impares = 0;

        arbol.ContarParesImpares(arbol.Raiz, ref pares, ref impares);

        Console.WriteLine($"\nNodos pares: {pares}");
        Console.WriteLine($"Nodos impares: {impares}");

        Console.WriteLine("\nProceso finalizado.");
    }
}
