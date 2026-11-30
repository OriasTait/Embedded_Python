using Orias_Python_API;
using System;

namespace Python_API_NET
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
            bool Good_Status = true;

            Console.WriteLine(".NET Testing\n");

            // Create an instance of the Python_API class
            Python_API My_Python_API = new();

            // Initialize the Python environment and capture any error messages
            string Result_Message = My_Python_API.Initialize_Python();

            // Check if there was an error message and print it to the console
            //if (!string.IsNullOrEmpty(Result_Message))
            if (My_Python_API.Python_State == "Error")
            {
                Console.WriteLine("Error initializing Python environment:");
                Console.WriteLine(My_Python_API.Python_State);
                Console.WriteLine(Result_Message);
                Good_Status = false;
            }

            if (Good_Status)
            {
                Console.WriteLine("Python_API NET test completed successfully.");
                // Run the Python Script
            }
            else
            {
                Console.WriteLine("Python_API NET test failed.");
            }

            Console.ReadKey();
        } // static void Main()
    } // static class Program
} // namespace Python_API_NET
