using System.Runtime.InteropServices;
using System.Text;
using Another_Class;
using Practice.CW;





namespace Practice
{
    internal class Program
    {
       public void print(int age,string name="no name")
        {
            Console.WriteLine($"hello {name} age :{age}");
        }
        static void Main(string[] args)
        {
            TypeB t = new TypeB();
            t.print();


            Program p=new Program();
            p.print(name:"moahemd",age:9);
           int mn=  MathHelp.Subtract(5, 3);
            Console.WriteLine(mn );


        }
    }
}
