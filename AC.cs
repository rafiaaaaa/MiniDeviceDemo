using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MiniDeviceDemo
{
	internal class AC : Device, IPowerable, IDimmable
	{
		public int Temp = 25;
		public AC(string serial) : base(serial)
		{
		}

		public override void Start()
		{
			Console.WriteLine($"AC {SerialNumber} is started at temperature {Temp}°C");
		}

		public void PowerOn()
		{
			Console.WriteLine($"AC {SerialNumber} is powered on");
		}

		public void Dim(int level)
		{
			Temp = level;
			Console.WriteLine($"AC {SerialNumber} dimmed to {Temp}°C");
		}
	}
}
