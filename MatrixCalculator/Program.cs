using System.Globalization;
using System.Numerics;

namespace MatrixCalculator;

class Program
{
    
    static void Main(string[] args)
    {
        Matrix.CreateRandomMatrix(5, 5, true).GetRow(2);


    }
}