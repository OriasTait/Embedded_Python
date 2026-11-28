using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Python_API
{
    internal partial class Embedded_Python
    {
        // Centralized Python configuration (initialized in Initialize_Python)
        private string Python_Home = string.Empty;
        private string Python_Lib = string.Empty;
        private string Python_Exe = string.Empty;

        public string Error_Message = string.Empty;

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
            bool Results = false;
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

            //=============
            // Setup Environment
            //=============
            Python_Home = Path.Combine(baseDir, "Python");
            Python_Lib = Path.Combine(Python_Home, "Lib");
            Environment.SetEnvironmentVariable("PYTHONHOME", Python_Home);
            Environment.SetEnvironmentVariable("PYTHONPATH", Python_Lib);
            Python_Exe = Path.Combine(Python_Home, "python.exe");

            //=============
            // Body
            //=============
            if (!File.Exists(Python_Exe))
            {
                Error_Message = $"python.exe not found at: {Python_Exe}";
                Console.Error.WriteLine(Error_Message);
                //return false;
            }
            else
            {
                Console.WriteLine($"Python environment initialized successfully.");
                Results = true;
            }

            //=============
            // Cleanup Environment
            //=============
            return Results;
        } // public bool Initialize()
    } // internal partial class Embedded_Python
} // namespace Python_API
