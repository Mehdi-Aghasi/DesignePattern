namespace AbstractFactory.sql;

public class SqlRepositoryFactory:IRepositoryAbstractFactory
{
    public IProductRepository createProductRepository() => new SqlProductRepository();
    public IOrderRepository createOrderRepository() => new SqlOrderRepository();

   
}