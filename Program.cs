using SRPOCP.Log;
using SRPOCP.Payment;
using SRPOCP.Shape;

namespace SRPOCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IShape shape = new Circle(5);
            Console.WriteLine($"Area of Circle with radius {5} is {shape.Area()}");
            IShape shape1 = new Square(4);
            Console.WriteLine($"Area of Square with side {4} is {shape1.Area()}");
            Console.WriteLine("-------------------");

            ILogger fileLogger = new FileLogger();
            Logger logger = new Logger(fileLogger);
            logger.Log("This is a file log message.");

            ILogger logger1 = new DatabaseLogger();
            Logger logger2 = new Logger(logger1);
            logger2.Log("This is a database log message.");

            // Payment processing
            PayPalPayment paypayPayment = new PayPalPayment();
            MomoPayment momoPayment = new MomoPayment();
            PaymentGateway paymentGateway1 = new PaymentGateway(paypayPayment);
            paymentGateway1.MakePayment(100.00m);
            PaymentGateway paymentGateway2 = new PaymentGateway(momoPayment);
            paymentGateway2.MakePayment(200.00m);
            Console.WriteLine("-------------------");
        }
    }
}