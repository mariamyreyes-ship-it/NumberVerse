using System;
using System.Collections.Generic;

// ================== DELEGADO ==================
public delegate T OperacionMatematica<T>(T a, T b);

// ================== CLASE GENÉRICA ==================
public class ListaNumerica<T>
{
    private List<T> numeros = new List<T>();

    public void Agregar(T numero)
    {
        numeros.Add(numero);
    }

    public T Operar(OperacionMatematica<T> operacion)
    {
        if (numeros.Count < 2)
            throw new InvalidOperationException(
                "Se necesitan al menos dos números para realizar la operación.");

        T resultado = numeros[0];

        for (int i = 1; i < numeros.Count; i++)
        {
            resultado = operacion(resultado, numeros[i]);
        }

        return resultado;
    }
}

// ================== OPERACIONES POR TIPO ==================
public static class OperacionesInt
{
    public static int Sumar(int a, int b) => a + b;
    public static int Restar(int a, int b) => a - b;
    public static int Multiplicar(int a, int b) => a * b;

    public static int Dividir(int a, int b)
    {
        if (b == 0)
            throw new DivideByZeroException("No se puede dividir entre cero.");
        return a / b;
    }
}

public static class OperacionesFloat
{
    public static float Sumar(float a, float b) => a + b;
    public static float Restar(float a, float b) => a - b;
    public static float Multiplicar(float a, float b) => a * b;

    public static float Dividir(float a, float b)
    {
        if (b == 0)
            throw new DivideByZeroException("No se puede dividir entre cero.");
        return a / b;
    }
}

public static class OperacionesDouble
{
    public static double Sumar(double a, double b) => a + b;
    public static double Restar(double a, double b) => a - b;
    public static double Multiplicar(double a, double b) => a * b;

    public static double Dividir(double a, double b)
    {
        if (b == 0)
            throw new DivideByZeroException("No se puede dividir entre cero.");
        return a / b;
    }
}

public static class OperacionesDecimal
{
    public static decimal Sumar(decimal a, decimal b) => a + b;
    public static decimal Restar(decimal a, decimal b) => a - b;
    public static decimal Multiplicar(decimal a, decimal b) => a * b;

    public static decimal Dividir(decimal a, decimal b)
    {
        if (b == 0)
            throw new DivideByZeroException("No se puede dividir entre cero.");
        return a / b;
    }
}

// ================== PROGRAMA PRINCIPAL ==================
class Program
{
    static void Main()
    {
        Console.WriteLine("Bienvenido a NumberVerse");
        Console.WriteLine("Elige el tipo de número:");
        Console.WriteLine("1. int");
        Console.WriteLine("2. float");
        Console.WriteLine("3. double");
        Console.WriteLine("4. decimal");

        Console.Write("Opción: ");
        int opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1: EjecutarInt(); break;
            case 2: EjecutarFloat(); break;
            case 3: EjecutarDouble(); break;
            case 4: EjecutarDecimal(); break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    static void EjecutarInt()
    {
        var lista = new ListaNumerica<int>();
        Menu(lista,
            OperacionesInt.Sumar,
            OperacionesInt.Restar,
            OperacionesInt.Multiplicar,
            OperacionesInt.Dividir,
            int.Parse);
    }

    static void EjecutarFloat()
    {
        var lista = new ListaNumerica<float>();
        Menu(lista,
            OperacionesFloat.Sumar,
            OperacionesFloat.Restar,
            OperacionesFloat.Multiplicar,
            OperacionesFloat.Dividir,
            float.Parse);
    }

    static void EjecutarDouble()
    {
        var lista = new ListaNumerica<double>();
        Menu(lista,
            OperacionesDouble.Sumar,
            OperacionesDouble.Restar,
            OperacionesDouble.Multiplicar,
            OperacionesDouble.Dividir,
            double.Parse);
    }

    static void EjecutarDecimal()
    {
        var lista = new ListaNumerica<decimal>();
        Menu(lista,
            OperacionesDecimal.Sumar,
            OperacionesDecimal.Restar,
            OperacionesDecimal.Multiplicar,
            OperacionesDecimal.Dividir,
            decimal.Parse);
    }

    static void Menu<T>(
        ListaNumerica<T> lista,
        OperacionMatematica<T> sumar,
        OperacionMatematica<T> restar,
        OperacionMatematica<T> multiplicar,
        OperacionMatematica<T> dividir,
        Func<string, T> convertir)
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n--- Menú ---");
            Console.WriteLine("1. Agregar número");
            Console.WriteLine("2. Sumar");
            Console.WriteLine("3. Restar");
            Console.WriteLine("4. Multiplicar");
            Console.WriteLine("5. Dividir");
            Console.WriteLine("6. Salir");

            try
            {
                Console.Write("Opción: ");
                int opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa un número: ");
                        T numero = convertir(Console.ReadLine());
                        lista.Agregar(numero);
                        Console.WriteLine("Número agregado.");
                        break;

                    case 2:
                        Console.WriteLine("Resultado: " + lista.Operar(sumar));
                        break;
                    case 3:
                        Console.WriteLine("Resultado: " + lista.Operar(restar));
                        break;
                    case 4:
                        Console.WriteLine("Resultado: " + lista.Operar(multiplicar));
                        break;
                    case 5:
                        Console.WriteLine("Resultado: " + lista.Operar(dividir));
                        break;
                    case 6:
                        salir = true;
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
