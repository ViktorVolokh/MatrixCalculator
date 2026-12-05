using System.Globalization;
using System.Numerics;

namespace MatrixCalculator;

class Program
{
    
    static void Main(string[] args)
    {
        Matrix.CreateRandomMatrix(5, 5, true).PrintMatrix();
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Matrix.CreateRandomMatrix(5, 5, false).PrintMatrix();
       
    }
}