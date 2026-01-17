using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDeviceDemo
{
	internal abstract class Device
	{
		public string SerialNumber { get; set; }

		public Device (string serial)
		{
			SerialNumber = serial;
		}

		public abstract void Start();

	}
}
