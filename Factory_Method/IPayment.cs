namespace Factory_Method
{
    public interface IPayment
    {
        void Process();
    }

    public class CreaditCardPayment(string cardNumber):IPayment
    {
        private string _cardNumber = cardNumber;

        public void Process()
        {
            Console.WriteLine($"Processing with {_cardNumber}");
        }
    }


    public class PaypalPayment(string Email):IPayment
    {
        private string _email=Email;

        public void Process()
        {
            Console.WriteLine($"Processing with {_email}");
        }
    }
}
