using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsExample_constructor
{
    internal class myclass
    {
        int a;//instance varaiables
        int b;
        /*synatx of constructor
        accessmodier classname()
        {

        }
         */
        //whenever object created constructor is called automatically
        public myclass()//we called this as a instance constructor(parmameterless or default constructor).
        {//constructor role assign the data to instance variables.
            Console.WriteLine("constructor is calling");
            a = 10;//assign the data directly to instance variables by using constructor
            b = 20;
        }
        public void display()
        {
            Console.WriteLine("a is:" + a);
            Console.WriteLine("b is:" + b);
        }
    }
}