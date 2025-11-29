namespace AbstractFactory.Mongo;

public class MongoRepositoryFactory : IRepositoryAbstractFactory
{
    public IProductRepository createProductRepository() => new MongoProductRepository();
    public IOrderRepository createOrderRepository() => new MongoOrderRepository();
      
}