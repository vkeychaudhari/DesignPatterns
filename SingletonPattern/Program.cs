using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SingletonPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Logger logger1 = Logger.GetInstance();
            Logger logger2 = Logger.GetInstance();

            logger1.Log("Application started");

            Console.WriteLine(logger1 == logger2);
        }
    }

    public sealed class Logger
    {
        private static Logger _instance;

        private Logger()
        {
        }

        public static Logger GetInstance()
        {
            if (_instance == null)
            {
                _instance = new Logger();
            }

            return _instance;
        }

        public void Log(string message)
        {
            Console.WriteLine($"Log: {message}");
        }
    }


    //Thread-safe Singleton
    //public sealed class Logger
    //{
    //    private static readonly Lazy<Logger> _instance =
    //        new Lazy<Logger>(() => new Logger());

    //    private Logger()
    //    {
    //    }

    //    public static Logger Instance => _instance.Value;

    //    public void Log(string message)
    //    {
    //        Console.WriteLine($"Log: {message}");
    //    }
    //}
}
