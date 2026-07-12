using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BuilderPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computer computer = new ComputerBuilder()
                    .SetProcessor("Intel Core i7")
                    .SetRam(16)
                    .SetStorage(512)
                    .AddGraphicsCard()
                    .AddBluetooth()
                    .Build();

            computer.ShowDetails();
        }
    }

    //Product Class
    public class Computer
    {
        public string Processor { get; set; } = string.Empty;
        public int Ram { get; set; }
        public int Storage { get; set; }
        public bool HasGraphicsCard { get; set; }
        public bool HasBluetooth { get; set; }

        public void ShowDetails()
        {
            Console.WriteLine($"Processor: {Processor}");
            Console.WriteLine($"RAM: {Ram} GB");
            Console.WriteLine($"Storage: {Storage} GB");
            Console.WriteLine($"Graphics Card: {HasGraphicsCard}");
            Console.WriteLine($"Bluetooth: {HasBluetooth}");
        }
    }

    //Builder Class
    public class ComputerBuilder
    {
        private readonly Computer _computer = new Computer();

        public ComputerBuilder SetProcessor(string processor)
        {
            _computer.Processor = processor;
            return this;
        }

        public ComputerBuilder SetRam(int ram)
        {
            _computer.Ram = ram;
            return this;
        }

        public ComputerBuilder SetStorage(int storage)
        {
            _computer.Storage = storage;
            return this;
        }

        public ComputerBuilder AddGraphicsCard()
        {
            _computer.HasGraphicsCard = true;
            return this;
        }

        public ComputerBuilder AddBluetooth()
        {
            _computer.HasBluetooth = true;
            return this;
        }

        public Computer Build()
        {
            return _computer;
        }
    }
}
