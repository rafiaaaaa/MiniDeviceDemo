using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniDeviceDemo
{
	internal class Camera : Device, IPowerable
	{
		public Camera(string serial) : base(serial) { }

		public override void Start()
		{
			Console.WriteLine($"Camera {SerialNumber} started");
		}

		public void PowerOn()
		{
			Console.WriteLine($"Camera {SerialNumber} powered on");
		}
	}
}
