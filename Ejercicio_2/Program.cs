// See https://aka.ms/new-console-template for more information
using System;

class Nodo
{
    public int Valor;
    public Nodo Izquierdo;
    public Nodo Derecho;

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

    // Insertar valores para crear el arbol manualmente
    public Nodo Insertar(Nodo nodo, int valor)
    {
        if (nodo == null)
        {
            return new Nodo(valor);
        }

        Console.WriteLine($"¿Insertar {valor} a la izquierda (I) o derecha (D) de {nodo.Valor}? ");
        char direccion = char.Parse(Console.ReadLine().ToUpper());

        if (direccion == 'I')
        {
            nodo.Izquierdo = Insertar(nodo.Izquierdo, valor);
        }
        else
        {
            nodo.Derecho = Insertar(nodo.Derecho, valor);
        }

        return nodo;
    }

    // Sección de los recorridos

    public void Preorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Console.Write(nodo.Valor + " ");
            Preorden(nodo.Izquierdo);
            Preorden(nodo.Derecho);
        }
    }

    public void Inorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Inorden(nodo.Izquierdo);
            Console.Write(nodo.Valor + " ");
            Inorden(nodo.Derecho);
        }
    }

    public void Postorden(Nodo nodo)
    {
        if (nodo != null)
        {
            Postorden(nodo.Izquierdo);
            Postorden(nodo.Derecho);
            Console.Write(nodo.Valor + " ");
        }
    }

    // Crear arbol espejo, intercambiando nodos
    public void ConvertirEnEspejo(Nodo nodo)
    {
        if (nodo == null) return;

        ConvertirEnEspejo(nodo.Izquierdo);
        ConvertirEnEspejo(nodo.Derecho);

        // Intercambio
        Nodo temp = nodo.Izquierdo;
        nodo.Izquierdo = nodo.Derecho;
        nodo.Derecho = temp;
    }
}

class Program
{
    static void Main()
    {
        ArbolBinario arbol = new ArbolBinario();

        //Crear el arbol
        Console.WriteLine("Ingrese el valor de la raíz:");
        arbol.Raiz = new Nodo(int.Parse(Console.ReadLine()));

        Console.WriteLine("¿Cuántos nodos más desea ingresar?");
        int cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            Console.WriteLine($"Ingrese el valor del nodo #{i + 1}:");
            int valor = int.Parse(Console.ReadLine());
            arbol.Insertar(arbol.Raiz, valor);
        }

        //Imprimir recorrido en arbol original
        Console.WriteLine("\nRecorrido Inorden:");
        arbol.Inorden(arbol.Raiz);

        Console.WriteLine("\nRecorrido Preorden:");
        arbol.Preorden(arbol.Raiz);

        Console.WriteLine("\nRecorrido Postorden:");
        arbol.Postorden(arbol.Raiz);

        //Convertir el arbol en espejo
        arbol.ConvertirEnEspejo(arbol.Raiz);

        Console.WriteLine("\nÁrbol convertido en espejo");

        // Recorridos del espejo
        Console.WriteLine("\nRecorrido Inorden (espejo):");
        arbol.Inorden(arbol.Raiz);

        Console.WriteLine("\nRecorrido Preorden (espejo):");
        arbol.Preorden(arbol.Raiz);

        Console.WriteLine("\nRecorrido Postorden (espejo):");
        arbol.Postorden(arbol.Raiz);

        Console.WriteLine("\n\nProceso finalizado.");
    }
}


