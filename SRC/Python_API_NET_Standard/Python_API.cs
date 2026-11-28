using Orias_Python_API;
using System;

namespace Python_API_NET_Standard
{
    public partial class Python_API
    {
        public void The_Test()
        {
            Console.WriteLine("Hello from The Test!");

            Embedded_Python My_Embedded_Python = new Embedded_Python();
            My_Embedded_Python.Initialize();
        } // public void The_Test()
    } // public partial class Python_API
} // namespace Python_API_NET_Standard
