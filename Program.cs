// See https://aka.ms/new-console-template for more information
using System.Collections.Concurrent;
using System.Diagnostics;

public static class Program
{
    static void Main(string[] args)
    {
        // function pura:
        // 1 si tiene los mismos input el resultado no tiene porque cambiar
        // 2 no tiene efectos colaterales, el objeto que recibe no se ve modificado y devuelve un nuevo objeto

        // Que papel tiene la memoizacion, como una funcion pura que recibe (1, 2) hace una sumatoria y devuelve 3
        // te puedes ahorrar el calculo guardando en una memoria cache
        // ahorrarte calculos complejos, es optimizacion de tiempo.

        Func<long, long> factorial = null;
        factorial = n => n > 1 ? n * factorial(n - 1) : 1;

        var stopwatch = Stopwatch.StartNew();
        
        for (int i = 0; i < 200000000; i++)
            factorial(9);

        Console.WriteLine("Without momoization :"+ stopwatch.ElapsedMilliseconds);

        //--------------------------------------------------

        var factorialMemoizada = factorial.Memoize();

        var stopwatch2 = Stopwatch.StartNew();

        for (int i = 0; i < 200000000; i++)
            factorialMemoizada(9);

        Console.WriteLine("With momoization :"+ stopwatch2.ElapsedMilliseconds);


    }
    public static Func<T, TResult> Memoize<T, TResult>(this Func<T, TResult> func)
    {
        // la utilizamos cuando hacemos concurrencia para ahorrarnos tiempo
        // entonces tenemos que proteger las transacciones

        var cache = new ConcurrentDictionary<T, TResult>();

        // la expresion lamda va a ser la representacion de la funcion
        // (a) -> funcion anonima.
        // recibe un parametro de entrada (a, func)
        // en nuestro caso es un 9, entonces lo va a buscar en el diccionario y si no esta
        // la va a agregar

        return (a) => cache.GetOrAdd(a, func);
    }
}