using Python_API;
using System;

namespace Python_API_NET
{
    public partial class Python_API
    {
        public void The_Test()
        {
            Console.WriteLine("Hello from The Test!");

            Embedded_Python My_Embedded_Python = new();
            bool fred = My_Embedded_Python.Initialize();
            Console.WriteLine($"Python initialization result: {fred}");
            if (!fred)
            {
                Console.WriteLine($"Error Message: {My_Embedded_Python.Error_Message}");
            }
        }
    } // public partial class Python_API
} // namespace Python_API_NET
