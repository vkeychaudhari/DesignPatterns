using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdapterPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ThirdPartyPaymentGateway gateway = new ThirdPartyPaymentGateway();

            IPaymentProcessor paymentProcessor = new PaymentAdapter(gateway);

            paymentProcessor.Pay(1500);
        }
    }

    //Application Interface
    public interface IPaymentProcessor
    {
        void Pay(decimal amount);
    }

    //Third-party Service
    public class ThirdPartyPaymentGateway
    {
        public void MakePayment(double amount)
        {
            Console.WriteLine($"Third-party payment: ₹{amount}");
        }
    }

    //Adapter
    public class PaymentAdapter : IPaymentProcessor
    {
        private readonly ThirdPartyPaymentGateway _gateway;

        public PaymentAdapter(ThirdPartyPaymentGateway gateway)
        {
            _gateway = gateway;
        }

        public void Pay(decimal amount)
        {
            _gateway.MakePayment((double)amount);
        }
    }
}
