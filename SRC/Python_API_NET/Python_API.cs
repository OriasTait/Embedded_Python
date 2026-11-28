using System;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Orias_Python_API
#pragma warning restore IDE0130 // Namespace does not match folder structure
{
    public partial class Python_API
    {
        public string Initialize_Python()
        /*
        ===========================================================================================
        PURPOSE:
        This method serves as a test harness for the Python_API class. It creates an instance of the
        Embedded_Python class and calls its Initialize() method to demonstrate the functionality of
        the Python_API class and the Embedded_Python class.
        -------------------------------------------------------------------------------------------
        PARAMETERS:
        - None
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - This method does not return any value. It prints the results of the test to the console.
        ===========================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            string Result_Message = string.Empty;

            //=============
            // Setup Environment
            //=============
            Embedded_Python My_Embedded_Python = new();
            bool Initialized = My_Embedded_Python.Initialize();

            //=============
            // Body
            //=============
            if (!Initialized)
            {
                Result_Message = $"Error Message: {My_Embedded_Python.Error_Message}";
            }

            //=============
            // Cleanup Environment
            //=============
            return Result_Message;
        } // public string Initialize_Python()
    } // public partial class Python_API
} // namespace Python_API_NET
