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

        public string? Error_Message { get => _Error_Message;/* private set => _Error_Message = value; */}
        private string _Error_Message = string.Empty;
    } // internal partial class Embedded_Python
} // namespace Python_API
