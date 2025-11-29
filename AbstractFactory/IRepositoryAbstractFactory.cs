namespace AbstractFactory
{
    public interface IRepositoryAbstractFactory
    {
        IProductRepository createProductRepository();
        IOrderRepository createOrderRepository();
    }
}
