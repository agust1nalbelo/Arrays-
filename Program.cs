using System;
class Program
{
    static void Main()
    {
        int[] numerosArrays = new int[5]; {
            Console.WriteLine("Ingrese los 5 numeros del array: ");
            NumerosArray(numerosArrays);
            SumaDeArrays(numerosArrays);
            NumeroGrande(numerosArrays);
            NumeroMenor(numerosArrays);
            DevolverPromedio(numerosArrays);
            int numeroaBuscar = 5;
            BusquedaLineal(numerosArrays, numeroaBuscar);
        }       

    }
    static int NumerosArray(int[] numerosArrays)
    {
        for (int numeritos = 0; numeritos < 5; numeritos++)
        {
            Console.WriteLine($"Numeros ingresados {numeritos + 1}: ");
            numerosArrays[numeritos] = int.Parse(Console.ReadLine());
        }
        return numerosArrays.Length;
    }
    static int SumaDeArrays(int[] numerosArrays) {
        int suma = 0;
       for (int numeritos = 0; numeritos <  numerosArrays.Length; numeritos++)
        {
            suma += numerosArrays[numeritos];
        }
        Console.WriteLine($"La suma de tus numeros: {suma}");
        return suma;
    }
    static void NumeroGrande(int[] numerosArrays)
    {
        int numeroGrande = 0;
        for (int numeritos = 0; numeritos < numerosArrays.Length; numeritos++)
        {
            if (numerosArrays[numeritos] > numeroGrande  )
            {
                numeroGrande = numerosArrays[numeritos];
            }
          
        }
        Console.WriteLine($"Numero grande: {numeroGrande}");
    }
    static void NumeroMenor(int [] numerosArrays)
    {
        int numeroMenor = numerosArrays[0]
        ;
        for(int numeritos = 1; numeritos  < numerosArrays.Length; numeritos++)
        {
            if (numerosArrays[numeritos] < numeroMenor ) 
            {
              numeroMenor = numerosArrays[numeritos];
            }
        }
        Console.WriteLine($"Numero menor: {numeroMenor}");

    }
    static void DevolverPromedio(int [] numerosArrays)
    {
        int suma = 0;
        for(int numeritos = 0; numeritos < numerosArrays.Length; numeritos++)
        {
            suma += numerosArrays[numeritos];
        }
        double promedio = (double)suma / numerosArrays.Length;
        Console.WriteLine($"Promedio de numeros: {promedio}");
    }
    static void BusquedaLineal(int [] numerosArrays, int buscarNumero)
    {
        
        bool encontrado = false;
        for (int numeritos = 0; numeritos < numerosArrays.Length; numeritos++)
        {
            if (numerosArrays[numeritos] == buscarNumero )
            {
                encontrado = true;
                Console.WriteLine($"Su elemento fue encontrado con exito en la posicion {numeritos} ");
                break;
            }
          
        }
        if (!encontrado)
        {
            Console.WriteLine("No se encontro un elemento");
        }
    }
    
}











