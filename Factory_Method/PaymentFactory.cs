namespace Factory_Method
{
    public static class PaymentFactory
    {
        public static IPayment CreatePayment(string type, string value)
        {
            
            switch (type)
            {
                case "CreaditCard":
                    return new CreaditCardPayment(value);
                case "PayPal" :
                    return new PaypalPayment(value);
                default:
                     throw new ArgumentException("نوع پرداخت نامعتبر");
            }
        }
    }
}
