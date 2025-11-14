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

    // Insertar correctamente en un Árbol Binario de Búsqueda (BST)
    public Nodo Insertar(Nodo nodo, int valor)
    {
        if (nodo == null)
            return new Nodo(valor);

        if (valor < nodo.Valor)
            nodo.Izquierdo = Insertar(nodo.Izquierdo, valor);
        else
            nodo.Derecho = Insertar(nodo.Derecho, valor);

        return nodo;
    }

    // Método para sumar todos los valores del árbol (recursivo)
    public int SumarValores(Nodo nodo)
    {
        if (nodo == null) return 0;
        return nodo.Valor + SumarValores(nodo.Izquierdo) + SumarValores(nodo.Derecho);
    }

    // Contar pares e impares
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

    // Recorrido Postorden
    public void Postorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Postorden(nodo.Izquierdo);
            Postorden(nodo.Derecho);
            Console.Write(nodo.Valor + " ");
        }
    }
}

class Program
{
    static void Main()
    {
        ArbolBinario arbol = new ArbolBinario();

        // Construcción del árbol BST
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

        // Sumar valores del árbol
        int suma = arbol.SumarValores(arbol.Raiz);

        // Contar pares e impares
        int pares = 0, impares = 0;
        arbol.ContarParesImpares(arbol.Raiz, ref pares, ref impares);

        // Mostrar resultados
        Console.WriteLine("\nRecorrido Postorden:");
        arbol.Postorden(arbol.Raiz);

        Console.WriteLine($"\n\nSuma total de valores: {suma}");
        Console.WriteLine($"Nodos pares: {pares}");
        Console.WriteLine($"Nodos impares: {impares}");

        Console.WriteLine("\nProceso finalizado.");
    }
}
