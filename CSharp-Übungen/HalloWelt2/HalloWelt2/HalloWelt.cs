using System;

namespace MeinHalloWeltProgramm
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Bitte gibt deinen Namen ein: ");
			string meinName = Console.ReadLine();
			Console.Write("Hallo " + args[0] + " " + meinName);
			Console.ReadKey();
		}
	}
}