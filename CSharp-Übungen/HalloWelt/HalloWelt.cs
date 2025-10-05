using System;

namespace MeinHalloWeltProgramm
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("Bitte gibt deinen Namen ein: ");
			string meinName = Console.ReadLine();
			Console.Write("Hallo " + meinName + ". Du wohnst in " + args[0] + " in " + args[1]);
			Console.ReadKey();
		}
	}
}