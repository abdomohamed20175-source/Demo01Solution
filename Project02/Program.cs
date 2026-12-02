using Practice.CW;

namespace Project02
{

    internal class Program
    {
        enum Grade
        {
            A,
            B,
            C, 
            D,
            F

                ,sgd=7

        }
        static void Main(string[] args)
        {
            Grade g = Grade.C | Grade.B|Grade.F;// bitwise operator 010 or 001 or 100=111
            Console.WriteLine(g);
        }
    }
}
