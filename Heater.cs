using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDeviceDemo
{
	internal class Heater: Device, IPowerable
	{
		public int Temperature;
		public Heater(String serial, int temp) : base(serial) {
			Temperature = temp;
		}

		public override void Start()
		{
			Console.WriteLine($"Heater {SerialNumber} started at temperature {Temperature}°C");
		}

		public virtual void PowerOn()
		{
			Console.WriteLine($"Heater {SerialNumber} is powered On with {Temperature}°C");
		}
	}
}
