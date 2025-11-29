namespace AbstractFactory.Mongo;

public class MongoProductRepository:IProductRepository
{
    public void AddProduct(string name)
    {
        Console.WriteLine($"Mongo: Add product {name}");
    }
}