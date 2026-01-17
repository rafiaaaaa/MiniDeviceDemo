using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDeviceDemo
{
	internal class Sensor: Device
	{
		public string Type { 
			get;
			set;
		}
		public Sensor(String serial, string type): base(serial) {
			Type = type;
		}

		public override void Start()
		{
			Console.WriteLine($"Sensor {SerialNumber} with type {Type} is started");
		}
	}
}
