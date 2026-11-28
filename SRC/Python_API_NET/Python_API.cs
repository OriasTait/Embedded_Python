using Python_API;

namespace Python_API_NET
{
    public partial class Python_API
    {
        public void The_Test()
        {
            Console.WriteLine("Hello from The Test!");

            Embedded_Python My_Embedded_Python = new();
            My_Embedded_Python.Initialize();
        }
    }
}
