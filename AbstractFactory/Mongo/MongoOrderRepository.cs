namespace AbstractFactory.Mongo;

public class MongoOrderRepository:IOrderRepository
{
    public void CreateOrder(int id)
    {
        Console.WriteLine($"Mongo: Create order {id}");
    }
}