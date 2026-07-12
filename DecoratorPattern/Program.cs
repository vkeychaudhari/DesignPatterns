using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ICoffee coffee = new BasicCoffee();

            coffee = new MilkDecorator(coffee);
            coffee = new ChocolateDecorator(coffee);

            Console.WriteLine(coffee.GetDescription());
            Console.WriteLine($"Total: ₹{coffee.GetCost()}");
        }
    }

    //Interface
    public interface ICoffee
    {
        string GetDescription();
        decimal GetCost();
    }

    // Basic Object
    public class BasicCoffee : ICoffee
    {
        public string GetDescription()
        {
            return "Basic Coffee";
        }

        public decimal GetCost()
        {
            return 50;
        }
    }

    //Base Decorator
    public abstract class CoffeeDecorator : ICoffee
    {
        protected readonly ICoffee Coffee;

        protected CoffeeDecorator(ICoffee coffee)
        {
            Coffee = coffee;
        }

        public abstract string GetDescription();
        public abstract decimal GetCost();
    }

    //Concrete Decorators

    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee)
        {
        }

        public override string GetDescription()
        {
            return Coffee.GetDescription() + ", Milk";
        }

        public override decimal GetCost()
        {
            return Coffee.GetCost() + 20;
        }
    }

    public class ChocolateDecorator : CoffeeDecorator
    {
        public ChocolateDecorator(ICoffee coffee) : base(coffee)
        {
        }

        public override string GetDescription()
        {
            return Coffee.GetDescription() + ", Chocolate";
        }

        public override decimal GetCost()
        {
            return Coffee.GetCost() + 30;
        }
    }
}
