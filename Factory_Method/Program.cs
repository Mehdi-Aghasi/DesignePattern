namespace Factory_Method
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //wrong
            //IPayment payment1 = new CreaditCardPayment("6032-3429-5586-0032");
            //IPayment payment2 = new PaypalPayment("mahdi@gmail.com");
            //payment1.Process();
            //payment2.Process();

            IPayment payment1 = PaymentFactory.CreatePayment("CreaditCard", "6032-3429-5586-0032");
            IPayment payment2 = PaymentFactory.CreatePayment("PayPal", "mahdi@gmail.com");
            payment1.Process();
            payment2.Process();

        }
    }
}
