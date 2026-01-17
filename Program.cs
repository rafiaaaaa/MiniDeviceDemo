using System;
using System.Collections.Generic;

namespace MiniDeviceDemo
{
	internal class Program
	{
		static void Main(string[] args)
		{
			List<Device> devices = new List<Device>
			{
				new Camera("CAM001"),
				new TV("TV001"),
				new Heater("HTR001", 25),
				new SmartHeater("SH001", 30),
				new AC("AC001"),
				new Sensor("SR001", "Motion")
			};

			Console.WriteLine("\n=======Powerable Devices=======");
			foreach ( IPowerable device in devices.OfType<IPowerable>())
			{
				device.PowerOn();
			}

			Console.WriteLine("\n=======All Devices=======");
			foreach(Device device in devices)
			{
				device.Start();
			}

			Console.WriteLine("\n=======Dimmable devices=======");
			foreach (IDimmable device in devices.OfType<IDimmable>())
			{
				device.Dim(20);
			}

			Console.WriteLine("\nAll devices powered on!");
		}
	}
}
