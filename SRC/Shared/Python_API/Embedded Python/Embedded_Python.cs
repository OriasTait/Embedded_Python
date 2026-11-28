using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Orias_Python_API
{
    internal partial class Embedded_Python
    {
        // Centralized Python configuration (initialized in Initialize_Python)
        private string Python_Home = string.Empty;
        private string Python_Lib = string.Empty;
        private string Python_Exe = string.Empty;

        public string Error_Message = string.Empty;
    } // internal partial class Embedded_Python
} // namespace Orias_Python_API
