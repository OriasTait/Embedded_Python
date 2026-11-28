//using Python_API;
using System;

namespace Python_API_NET
{
    static class Program
    {
        static void Main()
        {
            Console.WriteLine("Hello, World!");

            Python_API My_Python_API = new();
            My_Python_API.The_Test();

            Console.ReadKey();
        }
    }
}
