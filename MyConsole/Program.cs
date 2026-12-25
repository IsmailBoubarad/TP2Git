using System;

namespace MyConsole
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");
            Console.WriteLine("usage: app_name [options] required_input");
            Console.WriteLine("  options: ");
            Console.WriteLine("    -a, --argument     Does something");
            Console.WriteLine("    -b required        Does something with a value");
            Console.WriteLine("    -c, --command      Runs a command");
            Console.WriteLine("    -d [item1 item2]   Uses a list of items");
            Console.ReadKey();
        }
    }
}
