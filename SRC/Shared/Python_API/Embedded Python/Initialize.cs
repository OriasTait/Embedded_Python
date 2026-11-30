using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Orias_Python_API
{
    internal partial class Embedded_Python
    {
        public bool Initialize()
        /*
        ===========================================================================================
        PURPOSE:
        Initializes the Python environment by setting the necessary environment variables and
        verifying the presence of python.exe.
        -------------------------------------------------------------------------------------------
        PARAMETERS:
        - None
        -------------------------------------------------------------------------------------------
        OUTPUT:
        - Returns true if the Python environment was successfully initialized; otherwise,
          returns false.
        ===========================================================================================
        */
        {
            //=============
            // Variables - Standard
            //=============
            bool Results = true;
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            //=============
            // Setup Environment
            //=============
            Python_Home = Path.Combine(baseDir, "Python");
            Python_Lib = Path.Combine(Python_Home, "Lib");
            Environment.SetEnvironmentVariable("PYTHONHOME", Python_Home);
            Environment.SetEnvironmentVariable("PYTHONPATH", Python_Lib);
            Python_Exe = Path.Combine(Python_Home, "python2.exe");

            //=============
            // Body
            //=============
            // Capture the error message if python.exe is not found
            if (!File.Exists(Python_Exe))
            {
                _Python_State = Python_States.Error;
                Error_Message = $"python.exe not found at: {Python_Exe}";
                Results = false;
            }

            //=============
            // Cleanup Environment
            //=============
            return Results;
        } // public bool Initialize()
    } // internal partial class Embedded_Python
} // namespace Python_API
