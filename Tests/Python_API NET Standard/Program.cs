//using Python_API;
using System;

namespace Python_API_NET_Standard
{
    static class Program
    {
        static void Main()
        /*
        =======================================================================================
        PURPOSE:
        This is the main entry point for the Python_API NET test harness.  It creates an
        instance of the Python_API class and calls the The_Test() method to demonstrate the
        functionality of the Python_API class and the Embedded_Python class.
        ---------------------------------------------------------------------------------------
        NOTES:
        - The Python executable must be copied from the Builds directory to the output
          directory of this project because the Python_API class depends on it.
        - The project file was updated to include the Python executable in the output
          directory.
        ---------------------------------------------------------------------------------------
        OUTPUT:
        =======================================================================================
        */
        {
            Console.WriteLine("NET standard Testing\n");

            Python_API My_Python_API = new();
            My_Python_API.The_Test();

            Console.ReadKey();
        } // static void Main()
    } // static class Program
} // namespace Python_API_NET_Standard
