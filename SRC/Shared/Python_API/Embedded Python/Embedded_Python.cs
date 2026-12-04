using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Orias_Python_API
{
    internal partial class Embedded_Python
    {
        //=============
        // Fields
        //=============
        // Centralized Python configuration (initialized in Initialize_Python)
        private string Python_Home = string.Empty;
        private string Python_Lib = string.Empty;
        private string Python_Exe = string.Empty;

        // Processing Information
        private string _Error_Message = string.Empty;
        public string Error_Message
        {
            get { return _Error_Message; }
            set { _Error_Message = value; }
        }

        private enum Python_States
        {
            Uninitialized,
            Initialized,
            Error
        }

        // The state of the Python environment
        private Python_States _Python_State;

        public string Python_State
        {
            get
            {
                return _Python_State.ToString();
            }
        }

        //=============
        // Methods
        //=============
        public Embedded_Python()
        /*
        ===========================================================================================
        PURPOSE:
        This constructor initializes the Embedded_Python class and sets the initial state of the
        Python environment to Uninitialized.
        ===========================================================================================
        */
        {
            _Python_State = Python_States.Uninitialized;
        } // public Embedded_Python()

        ~Embedded_Python()
        /*
        ===========================================================================================
        PURPOSE:
        This destructor is called when the Embedded_Python class is being destroyed. It can be used
        to perform any necessary cleanup, such as releasing resources or closing connections.
        ===========================================================================================
        */
        {
            // Cleanup resources if necessary
        } // ~Embedded_Python()
    } // internal partial class Embedded_Python
} // namespace Orias_Python_API
