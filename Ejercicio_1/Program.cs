// See https://aka.ms/new-console-template for more information
 using System;

class Nodo
{
    public int Valor;
    public Nodo Izquierdo, Derecho;

    public Nodo(int valor)
    {
        Valor = valor;
        Izquierdo = Derecho = null;
    }
}

class ArbolBinario
{
    public Nodo Raiz;

    // Insertamos los valores que dá el usuario en el árbol
    public Nodo Insertar(Nodo nodo, int valor)
    {
        if (nodo == null)
            return new Nodo(valor);

        Console.WriteLine($"¿Insertar {valor} a la izquierda (I) o derecha (D) de {nodo.Valor}? ");
        char dir = char.Parse(Console.ReadLine().ToUpper());
        if (dir == 'I')
            nodo.Izquierdo = Insertar(nodo.Izquierdo, valor);
        else
            nodo.Derecho = Insertar(nodo.Derecho, valor);

        return nodo;
    }

    // Recorremos en preorden
    public void Preorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Console.Write(nodo.Valor + " ");
            Preorden(nodo.Izquierdo);
            Preorden(nodo.Derecho);
        }
    }

    // Contamos los nodos de forma recursiva
    public int ContarNodos(Nodo nodo)
    {
        if (nodo == null) return 0;
        return 1 + ContarNodos(nodo.Izquierdo) + ContarNodos(nodo.Derecho);
    }
}

class Program
{
    static void Main()
    {
        ArbolBinario arbol = new ArbolBinario();

        Console.WriteLine("Ingrese el valor de la raíz:");
        arbol.Raiz = new Nodo(int.Parse(Console.ReadLine()));

        Console.WriteLine("¿Cuántos nodos adicionales desea ingresar?");
        int n = int.Parse(Console.ReadLine());
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Ingrese el valor del nodo #{i + 1}:");
            int valor = int.Parse(Console.ReadLine());
            arbol.Raiz = arbol.Insertar(arbol.Raiz, valor);
        }

        Console.WriteLine("\nRecorrido preorden:");
        arbol.Preorden(arbol.Raiz);

        Console.WriteLine($"\nCantidad total de nodos:   {arbol.ContarNodos(arbol.Raiz)}");
    }
}

