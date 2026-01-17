using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDeviceDemo
{
	internal class TV: Device, IPowerable
	{
		public TV (string serial) : base (serial) { }

		public override void Start()
		{
			Console.WriteLine($"TV {SerialNumber} started");
		}

		public void PowerOn() {
			Console.WriteLine($"TV {SerialNumber} powered on");
		}
	}
}
