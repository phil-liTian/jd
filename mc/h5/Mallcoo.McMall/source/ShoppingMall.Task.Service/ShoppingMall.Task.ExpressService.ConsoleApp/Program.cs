using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.ExpressService.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            ExpressHandle.GetInstance.Subscribe();


            Console.ReadLine();

            //ExpressHandle.GetInstance.Stop();

            Console.ReadLine();
        }
    }
}
