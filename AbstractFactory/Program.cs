

using AbstractFactory.sql;

namespace AbstractFactory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var factory = new SqlRepositoryFactory(); // یا MongoRepositoryFactory

            var productRepo = factory.createProductRepository();
            var orderRepo = factory.createOrderRepository();

            productRepo.AddProduct("Laptop");
            orderRepo.CreateOrder(123);
        }
    }
}
