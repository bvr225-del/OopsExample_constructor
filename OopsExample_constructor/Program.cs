using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsExample_constructor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("before object is creating");
            //whenever object created constructor is called automatically
            //synatx of object creation:
            //classname objectname=new classname();
            myclass mc = new myclass();//creating object for myclass
            int objectaddress = mc.GetHashCode();
            Console.WriteLine("After object is creating");
            mc.display();
            Console.ReadLine();
        }
    }
}
