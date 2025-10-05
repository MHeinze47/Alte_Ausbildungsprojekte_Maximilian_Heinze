using System;

namespace Dateiänderungskontrolle
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            var batch = new BatchApplikation();
            var fehlerCode = batch.Run(args);
            Environment.Exit((int)fehlerCode);
        }
    }
}