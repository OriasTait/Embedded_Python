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
        {
            _Python_State = Python_States.Uninitialized;
        }

        ~Embedded_Python()
        {
            // Cleanup resources if necessary
        }
    } // internal partial class Embedded_Python
} // namespace Orias_Python_API
