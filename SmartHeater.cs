using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDeviceDemo
{
	internal class SmartHeater: Heater, IDimmable
	{
		public SmartHeater(string serial, int temp) : base(serial, temp)
		{
		}

		public override void Start()
		{
			Console.WriteLine($"Smart Heater {SerialNumber} is started at temperature {Temperature}°C");
		}

		public override void PowerOn()
		{
			Console.WriteLine($"Smart Heater {SerialNumber} is powered On with {Temperature}°C");
		}

		public void Dim(int level)
		{
			Temperature = level;
			Console.WriteLine($"Smart Heater {SerialNumber} dimmed to {Temperature}°C");
		}
	}
}
