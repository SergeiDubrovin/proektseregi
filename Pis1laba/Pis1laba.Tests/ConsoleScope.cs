using System;
using System.IO;

namespace Pis1laba.Tests
{
    public sealed class ConsoleScope : IDisposable
    {
        private readonly TextWriter _origOut;
        private readonly TextReader _origIn;
        public StringWriter Out { get; }

        public ConsoleScope(string input)
        {
            _origOut = Console.Out;
            _origIn = Console.In;
            Out = new StringWriter();
            Console.SetOut(Out);
            Console.SetIn(new StringReader(input));
        }

        public void Dispose()
        {
            Console.SetOut(_origOut);
            Console.SetIn(_origIn);
        }
    }
}