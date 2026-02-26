using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session04.PolyMorphism
{
	internal class Logger
	{
		public void Log (string message)
		{
			Console.WriteLine($"Log {message}");
		}
		public void Log(string message, string Level)
		{
			Console.WriteLine($"{message} , {Level}");
		}
		public void Log(string message , string Level, DateTime time)
		{
			Console.WriteLine($"{message} , {Level} , {time}");
		}
	}
}
